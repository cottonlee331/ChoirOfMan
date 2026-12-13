using System;
using System.Collections.Generic;
using UnityEngine;

/// 반주 루프(1마디 단위)와 액션 효과음을 PlayScheduled로 예약 재생.
public class MetronomeAudio : MonoBehaviour
{
    [Serializable]
    struct BgmClip{
        public int bpm;
        public int barCount;
        public int barIdx;
        public AudioClip[] clips;
    }
    [SerializeField] private Conductor conductor;

    [Header("반주 (BPM 단계별 1마디 루프)")]
    [SerializeField] private AudioSource loopSource;
    [SerializeField] private BgmClip[] bgmClips;

    [Header("트랜지션")]
    [SerializeField] private AudioSource[] transitionSources = new AudioSource[4];
    [SerializeField] private AudioClip transitionClip;

    [Header("선창")]
    [SerializeField] private AudioSource[] callSources = new AudioSource[32];

    [Header("액션 효과음")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip cupClip;

    void Awake(){
        // audiosource 객체 생성 및 등록 
        GameObject loopPool = new GameObject("LoopPool");
        loopPool.transform.SetParent(transform);
        var src = loopPool.AddComponent<AudioSource>();
        src.playOnAwake = false;
        loopSource = src;

        GameObject transitionPool = new GameObject("TransitionAudioPool");
        transitionPool.transform.SetParent(transform);
        for(int i = 0; i<transitionSources.Length; i++){
            src = transitionPool.AddComponent<AudioSource>();
            src.playOnAwake = false;
            transitionSources[i] = src;
        }

        GameObject callPool = new GameObject("CallAudioPool");
        callPool.transform.SetParent(transform);
        for(int i = 0; i<callSources.Length; i++){
            src = callPool.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.clip = cupClip;
            callSources[i] = src;
        }

        src = callPool.AddComponent<AudioSource>();
        src.playOnAwake = false;
        sfxSource = src;
        sfxSource.clip = cupClip;
    }

    public void StopAllScheduled(){
        for(int i = 0; i<transitionSources.Length; i++) transitionSources[i].Stop();
        for(int j = 0; j<transitionSources.Length; j++) callSources[j].Stop();
    }
    public void PauseBGM(){
        loopSource.Pause();
    }

    public void ResumeBGM(){
        loopSource.UnPause();
    }

    public void SetTransition(float beat){
        for(int i = 0; i<4; i++){
            if(i<conductor.CurrentBeat) continue;
            transitionSources[i].clip = transitionClip;
            transitionSources[i].PlayScheduled(conductor.BeatToDsp(beat+i));
        }
    }

    public void SetCall(float beat, List<BeatNote> beatNotes){
        for(int i = 0; i<beatNotes.Count; i++){
            if(beatNotes[i].Beat<conductor.CurrentBeat) continue;
            if(beatNotes[i].Type == NoteType.Hit)callSources[i].PlayScheduled(conductor.BeatToDsp(beat+beatNotes[i].Beat));
        }
    }

    public void SetBgm(float beat){
        loopSource.PlayScheduled(conductor.BeatToDsp(beat));
    }

    public void SetBarClip(int bar, float bpm)
    {
        // TODO: 현재 BPM에 맞는 루프 클립 선택 
        AudioClip clip = cupClip;
        for(int i = 0; i<bgmClips.Length; i++){
            if(bgmClips[i].barCount==bar && bgmClips[i].bpm == bpm) {
                Debug.Log($"BPM: {bpm} Bar: {bar} ClipIndex: {bgmClips[i].barIdx}");
                clip = bgmClips[i].clips[bgmClips[i].barIdx];
                if(bgmClips[i].barIdx<bgmClips[i].clips.Length-1) bgmClips[i].barIdx++;
            }
        }
        loopSource.clip = clip;
    }


    /// 플레이어 입력 즉시 재생 (판정과 무관, 손맛용)
    public void PlayActionSfxNow(BeatAction action)
    {
        if (sfxSource != null && cupClip != null) sfxSource.PlayOneShot(cupClip);
    }
}
