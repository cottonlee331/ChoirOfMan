using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>
    /// 라운드 하나를 전환 → 선창 → 응답 순서로 진행하는 상태기계.
    /// </summary>
    public class RoundSequencer : MonoBehaviour
    {
        [SerializeField] private Conductor conductor;
        [SerializeField] private JudgementSystem judgement;
        [SerializeField] private MetronomeAudio metronome;

        private RoundPhase phase;
        private RoundSpec _spec;
        private BeatPattern _pattern;

        public RoundPhase Phase => phase;

        /// <summary>선창 NPC가 노트를 칠 때 (연출용)</summary>
        public event Action<BeatNote> OnCallNote;
        public event Action<RoundPhase> OnPhaseChanged;
        public event Action<RoundResult> OnRoundEnd;

        public void PlayRound(RoundSpec spec, BeatPattern p)
        {
            _spec = spec;
            _pattern = p;
            // TODO:
            // 1) 다음 마디 시작 박에 conductor.SetTempo(spec.Bpm, startBeat)
            // 2) Transition 1마디 → Call N마디(선창 효과음 PlayActionSfx 예약 + OnCallNote)
            // 3) Response N마디: judgement.BeginResponse(p, conductor.BeatToDsp(responseStartBeat))
            // 4) 응답 끝나면 결과 모아서 OnRoundEnd
            SetPhase(RoundPhase.Transition);
        }

        private void SetPhase(RoundPhase next)
        {
            phase = next;
            OnPhaseChanged?.Invoke(next);
        }

        private void Update()
        {
            // TODO: conductor.CurrentBeat로 단계 전환, judgement.Tick(conductor.SmoothedDspTime)
        }
    }
}
