using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>수작업 시그니처 패턴 모음 (원작 컵타 리프 오마주)</summary>
    [CreateAssetMenu(fileName = "PatternLibrary", menuName = "ChoirOfMan/Pattern Library")]
    public class PatternLibrary : ScriptableObject
    {
        public List<BeatPattern> Signatures = new List<BeatPattern>();

        /// <summary>마디 수가 맞는 시그니처를 하나 고른다.</summary>
        public bool TryGet(int bars, SeededRandom rng, out BeatPattern pattern)
        {
            // TODO: Bars == bars 인 것들 중 rng로 하나 선택
            pattern = null;
            return false;
        }
    }
}
