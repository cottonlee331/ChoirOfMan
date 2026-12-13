using System;
using System.Collections.Generic;
using UnityEngine;

/// 응답 단계 판정. 입력과 가장 가까운 미판정 노트를 매칭, 액션이 다르면 Miss, 쉼 칸 입력은 헛박.
public class JudgementSystem : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private InputReader input;

    [Header("판정 범위 (ms)")]
    [SerializeField] private double perfectWindowMs = 100;
    [SerializeField] private double goodWindowMs = 200;

    /// 캘리브레이션 결과 (초 단위)
    public double LatencyOffset { get; set; }

    public event Action<BeatNote, Judgement, double> OnJudged; // note, 판정, 오차(ms)
    public event Action OnStray;    // 헛박

    private readonly List<BeatNote> _pending = new List<BeatNote>();
    private double _responseStartDsp;
    private bool _active;

    private void OnEnable()
    {
        if (input != null) input.OnAction += HandleInput;
        OnJudged += (note, _, _) => _pending.Remove(note);  // 판정 후 해당 노트 _pending에서 제거
        LatencyOffset = 0;
    }

    private void OnDisable()
    {
        if (input != null) input.OnAction -= HandleInput;
        OnJudged -= (note, _, _) => _pending.Remove(note);
    }

    public void BeginResponse(BeatPattern p, double startDsp)
    {
        _pending.Clear();
        _pending.AddRange(p.GetNotes());
        _responseStartDsp = startDsp;
        _active = true;
        Debug.Log("Judgement: BeginResponse");
    }


    public void ResumeResponse(double pauseDuration){
        _responseStartDsp += pauseDuration;
    }

    public void EndResponse()
    {
        Debug.Log("Judgement: EndResponse");
        _active = false;
        // TODO: 남은 _pending 전부 Miss 처리
        foreach (BeatNote note in _pending){
            OnJudged?.Invoke(note,Judgement.Miss,0);
            _pending.Remove(note);
        }
        if(_pending.Count!=0){
            _pending.Clear();
        }
        return;
    }

    /// 범위가 지난 노트를 Miss 처리 (매 프레임 호출)
    public void Tick(double nowDsp)
    {
        if (!_active || _pending.Count==0) return;
        double goalDsp = NoteDsp(_pending[0]);
        if(goalDsp+goodWindowMs*0.001<nowDsp-LatencyOffset) {
            double err = nowDsp-LatencyOffset-goalDsp;
            OnJudged?.Invoke(_pending[0],Judgement.Miss,err);
        }
        // TODO: noteDsp + goodWindow < nowDsp 인 노트 → Miss
    }

    private void HandleInput(BeatAction action, double inputDsp)
    {
        if (!_active || _pending.Count==0) return;
        double corrected = inputDsp - LatencyOffset;
        double nextDsp = NoteDsp(_pending[0]);
        double err = Math.Abs(nextDsp-corrected);
        if(err<=goodWindowMs*0.001){
            Judgement judge = Judgement.Miss;
            if(_pending[0].Action == action){
                judge = Judgement.Good;
                if(err<=perfectWindowMs*0.001) judge = Judgement.Perfect;
            }
            OnJudged?.Invoke(_pending[0],judge,err);

        }
        else OnStray?.Invoke();
        // TODO:
        // 1) 범위 안에서 가장 가까운 미판정 노트 찾기 (없으면 OnStray)
        // 2) 액션이 다르면 Miss, 같으면 |오차|로 Perfect/Good
        // 3) OnJudged 호출 후 _pending에서 제거
    }

    /// 노트의 예정 DSP 시각
    private double NoteDsp(BeatNote note) => conductor.BeatToDsp(conductor.DspToBeat(_responseStartDsp) + note.Beat);
}
