using System.Collections;
using TMPro;
using UnityEngine;

public class HUDView : MonoBehaviour
{
    private ScoreSystem _score;
    private LifeSystem _life;
    private RoundSequencer _sequencer;

    [SerializeField] GameObject ResultWindow;
    [SerializeField] private RectTransform FullPerfect; 
    [SerializeField] private RectTransform NextRound; 

    [SerializeField] GameObject ComboObj;
    [SerializeField] TMP_Text ScoreText;
    [SerializeField] TMP_Text ComboText;

    [SerializeField] private TextGlowPulse scoreGlow;
    [SerializeField] private TextGlowPulse[] comboGlow;

    [SerializeField] private SlotBar slotBar;
    private int _prevScore = 0;
    private int _prevCombo = 0;

    // Perfect, Good, Miss
    [SerializeField] private RectTransform JudgeEffect; 
    [SerializeField] private float duration = 0.2f;
    [SerializeField] private float deltaX = 100;
    private float _orgX;
    private Coroutine _running = null;


    private void Awake(){
        _orgX = JudgeEffect.anchoredPosition.x;
        for(int i = 0; i<JudgeEffect.childCount; i++) JudgeEffect.GetChild(i).gameObject.SetActive(false);
        ComboObj.SetActive(false);
    }
    public void Bind(ScoreSystem s, LifeSystem l, RoundSequencer r)
    {
        _score = s;
        _life = l;
        _sequencer = r;
        if (_score != null) {
            _score.OnChanged += Refresh;
            _score.OnJudged += ShowJudgement;
        }
        if (_life != null) _life.OnLivesChanged += _ => Refresh();
        if(_sequencer!=null){
            _sequencer.RoundSet += slotBar.Init;
            _sequencer.PhaseChanged += OnPhaseChanged;
            _sequencer.TransitionBeat += TransitonBeat;
            _sequencer.RoundEnd += ViewResult;
        }
        Refresh();
    }

    private void OnDestroy()
    {
        if (_score != null) {
            _score.OnChanged -= Refresh;
            _score.OnJudged -= ShowJudgement;
        }
        if (_life != null) _life.OnLivesChanged -= _ => Refresh();
        if(_sequencer!=null){
            _sequencer.RoundSet -= slotBar.Init;
            _sequencer.PhaseChanged -= OnPhaseChanged;
            _sequencer.TransitionBeat -= TransitonBeat;
            _sequencer.RoundEnd -= ViewResult;
        }
    }

    void OnPhaseChanged(RoundPhase? phase) {
        if(phase == RoundPhase.Result) ResultWindow.SetActive(true);
        else ResultWindow.SetActive(false);
        if(phase == RoundPhase.Transition) slotBar.Run();
    }

    private void ViewResult(RoundResult result){
        FullPerfect.gameObject.SetActive(false);
        NextRound.gameObject.SetActive(false);
        if(_running!=null) StopCoroutine(_running);
        if(result.IsFullPerfect){
            _running = StartCoroutine(MoveFullPerfect());
        }
        else{
            _running = StartCoroutine(MoveNextRound());
        }
    }

    private void TransitonBeat() => slotBar.SetResult(Judgement.Miss);

    private void ShowJudgement(int idx, Judgement j){
        // TODO: 판정 텍스트 팝업
        JudgeEffect.gameObject.SetActive(true);
        for(int i = 0; i<JudgeEffect.childCount; i++)
            JudgeEffect.GetChild(i).gameObject.SetActive(JudgeEffect.GetChild(i).name == j.ToString());

        if(_running!=null) StopCoroutine(_running);
        _running = StartCoroutine(MoveJudgeEff());
        slotBar.SetResult(j);
    }

    private IEnumerator MoveFullPerfect(){
        FullPerfect.gameObject.SetActive(true);
        float y = FullPerfect.anchoredPosition.y;
        float elapsed = 0f;

        while (elapsed < duration){
            elapsed += Time.deltaTime;               // 일시정지(timeScale 0) 때 같이 멈춤
            float t = Mathf.Clamp01(elapsed / duration);
            float p = t * t;                         // square: 느리게 출발해서 가속
            FullPerfect.anchoredPosition = new Vector2(Mathf.Lerp(_orgX-deltaX*10, _orgX, p), y);
            yield return null;
        }
        _running = StartCoroutine(MoveNextRound());
    }
    private IEnumerator MoveNextRound(){
        NextRound.gameObject.SetActive(true);
        float y = NextRound.anchoredPosition.y;
        float elapsed = 0f;

        while (elapsed < duration){
            elapsed += Time.deltaTime;               // 일시정지(timeScale 0) 때 같이 멈춤
            float t = Mathf.Clamp01(elapsed / duration);
            float p = t * t;                         // square: 느리게 출발해서 가속
            NextRound.anchoredPosition = new Vector2(Mathf.Lerp(_orgX-deltaX*30, _orgX, p), y);
            yield return null;
        }
        _running = null;
    }

    private IEnumerator MoveJudgeEff(){
        //Debug.Log("JudgeMoveStarted");
        float y = JudgeEffect.anchoredPosition.y;
        float elapsed = 0f;

        while (elapsed < duration){
            elapsed += Time.deltaTime;               // 일시정지(timeScale 0) 때 같이 멈춤
            float t = Mathf.Clamp01(elapsed / duration);
            float p = t * t;                         // square: 느리게 출발해서 가속
            JudgeEffect.anchoredPosition = new Vector2(Mathf.Lerp(_orgX-deltaX, _orgX, p), y);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < duration){
            elapsed += Time.deltaTime;               // 일시정지(timeScale 0) 때 같이 멈춤
            float t = Mathf.Clamp01(elapsed / duration);
            if (JudgeEffect != null) JudgeEffect.GetComponent<CanvasGroup>().alpha = 1f - t; // 서서히 사라짐
            yield return null;
        }

        JudgeEffect.gameObject.SetActive(false);
        _running = null;
    }

    public void ShowPhase(RoundPhase p)
    {
        // TODO: "들어봐" / "따라해!" 표시
    }

    private void Refresh()
    {
        // TODO: 점수/콤보/목숨 텍스트 갱신
        if (_score == null) return;
        ComboObj.SetActive(_score.Combo>0);

        if (_score.Score > _prevScore) scoreGlow.Play();
        if (_score.Combo > _prevCombo)
            foreach(var comboOjb in comboGlow) comboOjb.Play();
        _prevScore = _score.Score;
        _prevCombo = _score.Combo;
        ScoreText.text = _score.Score.ToString();
        ComboText.text = _score.Combo.ToString();
    }
}