using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>
    /// 반주 루프(1마디 단위)와 액션 효과음을 PlayScheduled로 예약 재생.
    /// </summary>
    public class MetronomeAudio : MonoBehaviour
    {
        [SerializeField] private Conductor conductor;

        [Header("반주 (BPM 단계별 1마디 루프)")]
        [SerializeField] private AudioSource[] loopSources; // 번갈아 쓰는 2개 이상
        [SerializeField] private AudioClip[] barLoops;

        [Header("액션 효과음")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip leftCupClip;
        [SerializeField] private AudioClip rightCupClip;
        [SerializeField] private AudioClip clashClip;

        /// <summary>bar번째 마디의 반주를 dsp 시각에 예약</summary>
        public void ScheduleBar(int bar, double dsp)
        {
            // TODO: 현재 BPM에 맞는 루프 클립 선택 → loopSources[bar % n].PlayScheduled(dsp)
        }

        /// <summary>선창 노트처럼 미리 정해진 시각에 효과음 예약</summary>
        public void PlayActionSfx(BeatAction action, double dsp)
        {
            // TODO: 예약용 AudioSource 풀에서 꺼내 PlayScheduled(dsp)
        }

        /// <summary>플레이어 입력 즉시 재생 (판정과 무관, 손맛용)</summary>
        public void PlayActionSfxNow(BeatAction action)
        {
            var clip = GetClip(action);
            if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
        }

        private AudioClip GetClip(BeatAction action)
        {
            switch (action)
            {
                case BeatAction.LeftCup: return leftCupClip;
                case BeatAction.RightCup: return rightCupClip;
                default: return clashClip;
            }
        }
    }
}
