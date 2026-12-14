using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using UnityEngine.UI;

// 설정 패널: 볼륨 + 싱크 보정(캘리브레이션)
public class SettingsView : MonoBehaviour
{
    [Header("Windows")]
    [SerializeField] private GameObject settingWindow;
    [SerializeField] private GameObject settingContent;
    [SerializeField] private GameObject calibrationContent;

    [Header("Contents")]
    [SerializeField] private TMP_Text bgmText;
    [SerializeField] private TMP_Text sfxText;
    [SerializeField] private TMP_InputField caliText;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    

    [Header("캘리브레이션")]
    [SerializeField] private int tapCount = 8;
    [SerializeField] private Conductor conductor;

    [SerializeField] private GameObject discriptionWindow;
    [SerializeField] private CanvasGroup beatObj;
    [SerializeField] private TMP_Text countDownText;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clip;
    private readonly Dictionary<int, double> _offsets = new Dictionary<int, double>();
    public double CalibratedOffsetMs { get; private set; }
    private bool isCalibration = false;

    private InputAction _caliAction;

    void OnEnable(){
        conductor.OnBeat += OnBeat;
        var gm = GameManager.Instance;
        bgmSlider.SetValueWithoutNotify(gm.Save.Profile.BgmVolume);
        sfxSlider.SetValueWithoutNotify(gm.Save.Profile.SfxVolume);
        _caliAction.Enable();
    }

    void OnDisable(){
        conductor.OnBeat -= OnBeat;
        _caliAction.Disable();
    }

    void OnDestroy(){
        _caliAction?.Dispose();
    }

    void Awake(){
        _caliAction = new InputAction("Clash", InputActionType.Button, "<Keyboard>/space");
        _caliAction.performed+=_=>OnCaliBeatButton();
    }

    void Start(){
        var gm = GameManager.Instance;
        gm.Mixer.SetFloat("BgmVolume",ToDecibel(gm.Save.Profile.BgmVolume));
        gm.Mixer.SetFloat("SfxVolume",ToDecibel(gm.Save.Profile.SfxVolume));
    }

    void Update(){
        if(isCalibration && discriptionWindow.activeSelf && conductor.CurrentBeat>3.5) discriptionWindow.SetActive(false);
    }

    

    public void OnBgmVolumeChanged(float v) {
        var gm = GameManager.Instance;
        if (gm == null) return;
        gm.Save.Profile.BgmVolume = v;
        gm.Save.Save();
        gm.Mixer.SetFloat("BgmVolume",ToDecibel(v));
        Debug.Log(v);
        Refresh();
    }

    public void OnSfxVolumeChanged(float v){
        var gm = GameManager.Instance;
        if (gm == null) return;
        gm.Save.Profile.SfxVolume = v;
        gm.Save.Save();
        gm.Mixer.SetFloat("SfxVolume",ToDecibel(v));
        Refresh();
    }

    private static float ToDecibel(float v){
        return v <= 0.0001f ? -80f : Mathf.Log10(v) * 20f; // 0 → 무음, 1 → 0dB
    }

    public void OnOpenSetting(){
        settingWindow.SetActive(true);
        calibrationContent.SetActive(false);
        settingContent.SetActive(true);
        Refresh();
    }

    public void OnCloseSetting(){
        if(calibrationContent.activeSelf){
            StopAllCoroutines();
            conductor.Stop();
            isCalibration = false;
            calibrationContent.SetActive(false);
            settingContent.SetActive(true);
            Refresh();
        }
        else{
            settingWindow.SetActive(false);
        }
        // 캘리브레이션 화면인 경우 설정창으로 복귀
        // 설정창인 경우 설정창 닫기
    }

    public void OnSetCaliButton(){
        settingContent.SetActive(false);
        calibrationContent.SetActive(true);
        discriptionWindow.SetActive(true);
        countDownText.text = "";
    }

    public void OnCaliInputFieldChange(string input){
        FinishCalibration(double.Parse(input));
    }

    /// <summary>메트로놈에 맞춰 tapCount번 탭 → 평균 오차를 LatencyOffsetMs로 저장</summary>
    public void BeginCalibration(){
        if(isCalibration) return;
        isCalibration = true;
        conductor.SetTempo(93,0);
        conductor.StartAt(AudioSettings.dspTime);
        // TODO: 메트로놈 재생, 탭 시각 수집, 평균 오차 계산 후 FinishCalibration 호출
    }

    private void OnBeat(int beat){
        if(beat < 4) countDownText.text = $"{4-beat}";
        else if(beat==4+tapCount){
            isCalibration = false;
            FinishCalibration(CalcAverageOffset());
            return;
        }
        source.PlayOneShot(clip);
        StartCoroutine(BeatLightUP());
    }

    private void Refresh(){
        var gm = GameManager.Instance;
        if (gm == null) return;
        bgmText.text = $"{(int)(gm.Save.Profile.BgmVolume*100)}";
        sfxText.text = $"{(int)(gm.Save.Profile.SfxVolume*100)}";
        caliText.text = gm.Save.Profile.LatencyOffsetMs.ToString("F2");

        Debug.Log($"{(int)(gm.Save.Profile.SfxVolume*100)} / {(int)(gm.Save.Profile.BgmVolume*100)}");
    }

    public void OnCaliBeatButton() {
        if(!isCalibration) return;
        int beat = (int) Math.Round(conductor.CurrentBeat);
        if(beat<4 || beat>=4+tapCount) return;
        double offset  = conductor.BeatToDsp(conductor.CurrentBeat) - conductor.BeatToDsp(beat);
        if(_offsets.ContainsKey(beat) && Math.Abs(_offsets[beat])<Math.Abs(offset)) return;
        _offsets[beat] = offset;
    }

    private double CalcAverageOffset(){
        double avrg = 0;
        foreach(var offset in _offsets) avrg+=offset.Value;
        avrg/=_offsets.Count;
        return avrg;
    }

    private void FinishCalibration(double offsetMs)
    {
        conductor.Stop();
        CalibratedOffsetMs = offsetMs;
        var gm = GameManager.Instance;
        if (gm == null) return;
        gm.Save.Profile.LatencyOffsetMs = offsetMs;
        gm.Save.Save();
        OnCloseSetting();
    }

    private IEnumerator BeatLightUP(){
        float elapsed = 0f;
        const float duration = 0.2f;
        while (elapsed < duration){
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            if (beatObj != null) beatObj.alpha = 1f - t; // 서서히 사라짐
            yield return null;
        }
    }
}
