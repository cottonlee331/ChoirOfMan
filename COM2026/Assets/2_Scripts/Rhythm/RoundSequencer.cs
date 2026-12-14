using System;
using System.Collections.Generic;
using UnityEngine;

/// 라운드 하나를 전환 → 선창 → 응답 순서로 진행하는 상태기계.
public class RoundSequencer : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private JudgementSystem judgement;
    [SerializeField] private MetronomeAudio metronome;
    [SerializeField] private InputReader inputReader;

    private RoundPhase? phase = null;
    private RoundSpec _spec;
    private BeatPattern _pattern;
    private RoundResult _result;

    private Dictionary<RoundPhase?,float> phasebeat = new Dictionary<RoundPhase?, float>();
    private int callIndex = 0;

    private float _resultTime;
    private float _roundTimer;
    private bool _isPause = false;

    public RoundPhase? Phase => phase;

    public event Action<BeatPattern,Conductor> RoundSet;
    public event Action TransitionBeat;
    public event Action<BeatNote> CallNote;
    public event Action<RoundPhase?> PhaseChanged;
    public event Action<RoundResult> RoundEnd;

    void OnEnable(){
        PhaseChanged += _ => OnPhaseChanged();
        conductor.OnBeat += OnBeat;
        judgement.OnJudged += (_, judge, _) => OnJudged(judge);
    }

    void OnDisable(){
        PhaseChanged -= _ => OnPhaseChanged();
        conductor.OnBeat -= OnBeat;
        judgement.OnJudged -= (_, judge, _) => OnJudged(judge);
    }


    public void PauseRound(){
        _isPause = true;
        Time.timeScale = 0;
        conductor.Pause();
        inputReader.gameObject.SetActive(false);
        if(phase == RoundPhase.Transition) metronome.StopScheduledBGM();
        else metronome.PauseBGM();
        metronome.StopAllScheduledSFX();
    }

    public void ResumeRound(){
        double duration = conductor.Resume();
        if(phase == RoundPhase.Transition) {
            metronome.SetTransition(phasebeat[RoundPhase.Transition]);
            metronome.SetCall(phasebeat[RoundPhase.Response],_pattern.GetNotes());
            metronome.SetBgm(phasebeat[RoundPhase.Response]);
        }
        if(phase == RoundPhase.Call) metronome.SetCall(phasebeat[RoundPhase.Call],_pattern.GetNotes());
        if(phase == RoundPhase.Response) {
            metronome.SetCall(phasebeat[RoundPhase.Response],_pattern.GetNotes());
            judgement.ResumeResponse(duration);
            metronome.ResumeBGM();
        }
        inputReader.gameObject.SetActive(true);
        Time.timeScale = 1;
        _isPause = false;
    }
    public void SetResultTime(float time) => _resultTime = time;

    public void EndGame() => phase = null;

    public void PlayRound(RoundSpec spec, BeatPattern p)
    {
        _spec = spec;
        _pattern = p;
        conductor.SetTempo(spec.Bpm,0);
        _result = new RoundResult();

        // phasebeat[RoundPhase.Transition] = 0;
        // phasebeat[RoundPhase.Call] = phasebeat[RoundPhase.Transition]+4;
        // phasebeat[RoundPhase.Response] = phasebeat[RoundPhase.Call]+_pattern.SlotCount*0.5f;
        // phasebeat[RoundPhase.Result] = phasebeat[RoundPhase.Response]+_pattern.SlotCount*0.5f;

        // CallPhase 삭제 코드
        phasebeat[RoundPhase.Transition] = 0;
        phasebeat[RoundPhase.Response] = phasebeat[RoundPhase.Transition]+4;
        phasebeat[RoundPhase.Result] = phasebeat[RoundPhase.Response]+_pattern.SlotCount*0.5f;

        metronome.SetBarClip(spec.Bars, spec.Bpm);
        RoundSet?.Invoke(_pattern,conductor);
        // TODO:
        // 1) 다음 마디 시작 박에 conductor.SetTempo(spec.Bpm, startBeat)
        // 2) Transition 1마디 → Call N마디(선창 효과음 PlayActionSfx 예약 + OnCallNote)
        // 3) Response N마디: judgement.BeginResponse(p, conductor.BeatToDsp(responseStartBeat))
        // 4) 응답 끝나면 결과 모아서 OnRoundEnd
        if(phase==null) SetPhase(RoundPhase.Transition);
    }

    private void SetPhase(RoundPhase? next){
        if(next == null) return;
        phase = next;
        PhaseChanged?.Invoke(next);
    }

    private void OnBeat(int beat){
        Debug.Log($"Onbeat {beat}");
        if(beat == 0) return;
        foreach(var bt in phasebeat){
            if(bt.Value == beat) {
                SetPhase(bt.Key);
                break;
            }
        }
        if(phase == RoundPhase.Transition) TransitionBeat?.Invoke();
    }

    private void OnJudged(Judgement judge){
        switch(judge){
            case Judgement.Perfect:
                _result.Perfect++;
            break;
            case Judgement.Good:
                _result.Good++;
            break;
            case Judgement.Miss:
                _result.Miss++;
                if(GameManager.Instance!=null && !_result.Failed && _result.Miss >= GameManager.Instance.SelectedMode.FailMissThreshold) _result.Failed = true;
            break;
        }
    }

    private void Update()
    {
        if(_isPause) return;
        judgement.Tick(conductor.SmoothedDspTime);
        if(phase == RoundPhase.Result){
            _roundTimer -= Time.deltaTime;
            if(_roundTimer<=0) SetPhase(RoundPhase.Transition);
        }
        else if (callIndex==_pattern.SlotCount) return;
        else if(phase == RoundPhase.Call && conductor.CurrentBeat >= phasebeat[RoundPhase.Call]+_pattern.SlotToBeat(callIndex)) 
            CallNote?.Invoke(_pattern.GetNoteByIndex(callIndex++));
        else if(phase == RoundPhase.Response && conductor.CurrentBeat >= phasebeat[RoundPhase.Response]+_pattern.SlotToBeat(callIndex)) 
            CallNote?.Invoke(_pattern.GetNoteByIndex(callIndex++));
    }

    private void OnPhaseChanged(){
        if(phase==null) return;
        switch(phase){
            case RoundPhase.Transition:
                conductor.StartAt(AudioSettings.dspTime);
                metronome.SetTransition(phasebeat[phase]);
                metronome.SetCall(phasebeat[RoundPhase.Response],_pattern.GetNotes());
                metronome.SetBgm(phasebeat[RoundPhase.Response]);
                TransitionBeat?.Invoke();
            break;
            case RoundPhase.Call:
                callIndex = 0;
                metronome.SetCall(phasebeat[phase],_pattern.GetNotes());
                metronome.SetBgm(phasebeat[phase]);
            break;
            case RoundPhase.Response:
                callIndex = 0;
                //metronome.SetCall(phasebeat[phase],_pattern.GetNotes());
                //metronome.SetBgm(phasebeat[phase]);
                judgement.BeginResponse(_pattern,conductor.BeatToDsp(phasebeat[phase]));
            break;
            case RoundPhase.Result:
                judgement.EndResponse();
                conductor.Stop();
                _roundTimer = _resultTime;
                metronome.PlayRoundResultSFX(_result);
                RoundEnd?.Invoke(_result);
            break;
        }
        Debug.Log($"PhaseChange: {phase.ToString()}");
    }

}