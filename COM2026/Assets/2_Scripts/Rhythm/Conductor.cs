using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>
    /// 박자 시계의 유일한 기준. dspTime 기반, 템포 변경 지점 목록으로 박 ↔ DSP 시각 변환.
    /// </summary>
    public class Conductor : MonoBehaviour
    {
        private struct TempoSegment
        {
            public double StartBeat;
            public double StartDsp;
            public double Bpm;
        }

        private readonly List<TempoSegment> _segments = new List<TempoSegment>();
        private int _lastBeat = int.MinValue;
        private bool _running;

        public double Bpm { get; private set; } = 90;
        public double CurrentBeat => _running ? DspToBeat(SmoothedDspTime) : 0;
        public bool IsRunning => _running;

        /// <summary>정수 박이 바뀔 때마다 호출</summary>
        public event Action<int> OnBeat;

        /// <summary>
        /// WebGL에서 dspTime 갱신이 띄엄띄엄일 수 있어 프레임 사이를 보간한 값.
        /// </summary>
        public double SmoothedDspTime
        {
            get
            {
                // TODO: realtimeSinceStartupAsDouble 기준 보간/스무딩
                return AudioSettings.dspTime;
            }
        }

        public void StartAt(double dsp)
        {
            _segments.Clear();
            _segments.Add(new TempoSegment { StartBeat = 0, StartDsp = dsp, Bpm = Bpm });
            _lastBeat = int.MinValue;
            _running = true;
        }

        public void Stop() => _running = false;

        /// <summary>atBeat 지점부터 bpm으로 템포 변경 (보통 라운드 경계 = 마디 시작)</summary>
        public void SetTempo(double bpm, double atBeat)
        {
            if (_segments.Count == 0)
            {
                Bpm = bpm;
                return;
            }
            double dsp = BeatToDsp(atBeat);
            _segments.Add(new TempoSegment { StartBeat = atBeat, StartDsp = dsp, Bpm = bpm });
            Bpm = bpm; // TODO: atBeat 도달 시점에 갱신하도록 변경
        }

        public double BeatToDsp(double beat)
        {
            var seg = FindSegmentByBeat(beat);
            return seg.StartDsp + (beat - seg.StartBeat) * 60.0 / seg.Bpm;
        }

        public double DspToBeat(double dsp)
        {
            var seg = _segments[0];
            for (int i = 1; i < _segments.Count; i++)
            {
                if (_segments[i].StartDsp <= dsp) seg = _segments[i];
                else break;
            }
            return seg.StartBeat + (dsp - seg.StartDsp) * seg.Bpm / 60.0;
        }

        private TempoSegment FindSegmentByBeat(double beat)
        {
            var seg = _segments[0];
            for (int i = 1; i < _segments.Count; i++)
            {
                if (_segments[i].StartBeat <= beat) seg = _segments[i];
                else break;
            }
            return seg;
        }

        private void Update()
        {
            if (!_running) return;
            int beat = (int)Math.Floor(CurrentBeat);
            if (beat != _lastBeat)
            {
                _lastBeat = beat;
                OnBeat?.Invoke(beat);
            }
        }
    }
}
