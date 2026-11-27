using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>
    /// 시드 기반 패턴 생성기 (기획서 5장). MonoBehaviour가 아니라 에디터 테스트가 쉬움.
    /// </summary>
    public class PatternGenerator
    {
        private const int MaxRetry = 10;

        private readonly PatternLibrary _library;
        private BeatPattern _previous;

        public PatternGenerator(PatternLibrary library)
        {
            _library = library;
        }

        public BeatPattern Generate(RoundSpec spec, SeededRandom rng)
        {
            PatternRule rule = spec.Rule;

            // 6. 시그니처 패턴
            if (_library != null && rng.Chance(rule.SignatureChance)
                && _library.TryGet(spec.Bars, rng, out var signature))
            {
                _previous = signature;
                return signature;
            }

            BeatPattern pattern = null;
            for (int attempt = 0; attempt < MaxRetry; attempt++)
            {
                pattern = BuildOnce(spec, rule, rng);
                if (IsValid(pattern, spec)) break;
            }

            _previous = pattern;
            return pattern;
        }

        private BeatPattern BuildOnce(RoundSpec spec, PatternRule rule, SeededRandom rng)
        {
            // 1. 그리드: 8칸, AllowSixteenth면 16칸 ("따닥" 2연타 형태로만)
            int slotsPerBar = rule.AllowSixteenth ? 16 : 8;
            var pattern = new BeatPattern(spec.Bars, slotsPerBar);

            // 1마디 첫 칸은 항상 단타 (기준점)
            pattern.Slots[0] = NoteSlot.Hit(BeatAction.LeftCup);

            // TODO 2. 칸마다 단타 확률 = Density × (정박 1.0 / 엇박 OffbeatWeight)
            // TODO 3. MaxConsecutive 연속 제한
            // TODO 4. 액션: 왼↔오 교대(SameSideChance), 부딪힘(ClashRatio, 정박/마디 끝 가중)
            return pattern;
        }

        private bool IsValid(BeatPattern pattern, RoundSpec spec)
        {
            // TODO 5. 단타 수 >= Bars*2, 직전 패턴과 동일하지 않은지 검사
            return true;
        }
    }
}
