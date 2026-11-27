using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>
    /// 응답 단계 판정. 입력과 가장 가까운 미판정 노트를 매칭, 액션이 다르면 Miss, 쉼 칸 입력은 헛박.
    /// </summary>
    public class JudgementSystem : MonoBehaviour
    {
        [SerializeField] private Conductor conductor;
        [SerializeField] private InputReader input;

        [Header("판정 범위 (ms)")]
        [SerializeField] private double perfectWindowMs = 45;
        [SerializeField] private double goodWindowMs = 100;

        /// <summary>캘리브레이션 결과 (초 단위)</summary>
        public double LatencyOffset { get; set; }

        public event Action<BeatNote, Judgement, double> OnJudged; // note, 판정, 오차(ms)
        public event Action OnStray;                               // 헛박

        private readonly List<BeatNote> _pending = new List<BeatNote>();
        private double _responseStartDsp;
        private bool _active;

        private void OnEnable()
        {
            if (input != null) input.OnAction += HandleInput;
        }

        private void OnDisable()
        {
            if (input != null) input.OnAction -= HandleInput;
        }

        public void BeginResponse(BeatPattern p, double startDsp)
        {
            _pending.Clear();
            _pending.AddRange(p.GetHits());
            _responseStartDsp = startDsp;
            _active = true;
        }

        public void EndResponse()
        {
            _active = false;
            // TODO: 남은 _pending 전부 Miss 처리
        }

        /// <summary>범위가 지난 노트를 Miss 처리 (매 프레임 호출)</summary>
        public void Tick(double nowDsp)
        {
            if (!_active) return;
            // TODO: noteDsp + goodWindow < nowDsp 인 노트 → Miss
        }

        private void HandleInput(BeatAction action, double inputDsp)
        {
            if (!_active) return;
            double corrected = inputDsp - LatencyOffset;
            // TODO:
            // 1) 범위 안에서 가장 가까운 미판정 노트 찾기 (없으면 OnStray)
            // 2) 액션이 다르면 Miss, 같으면 |오차|로 Perfect/Good
            // 3) OnJudged 호출 후 _pending에서 제거
        }

        /// <summary>노트의 예정 DSP 시각</summary>
        private double NoteDsp(BeatNote note) => conductor.BeatToDsp(conductor.DspToBeat(_responseStartDsp) + note.Beat);
    }
}
