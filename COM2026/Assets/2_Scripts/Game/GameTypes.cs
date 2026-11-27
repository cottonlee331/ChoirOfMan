using System;
using UnityEngine;

// 게임 데이터 타입: enum, 라운드 스펙/결과, 세션 상태
namespace ChoirOfMan
{
    public enum SeedPolicy
    {
        Fixed,   // 기본모드: 버전별 고정 시드 (리더보드 공정)
        Random,  // 마라톤: 판마다 랜덤
        Daily    // 선택: 날짜 기반
    }

    public enum SceneId
    {
        TitleScene,
        GameScene
    }

    /// <summary>패턴 생성 규칙 (기획서 5장)</summary>
    [Serializable]
    public class PatternRule
    {
        public bool AllowSixteenth = false;       // 마라톤 최고 난이도만 true
        [Range(0f, 1f)] public float Density = 0.5f;
        [Range(0f, 1f)] public float OffbeatWeight = 0.5f;
        public int MaxConsecutive = 4;
        [Range(0f, 1f)] public float SameSideChance = 0.3f;
        [Range(0f, 1f)] public float ClashRatio = 0f; // ClashUnlockLevel 전에는 0
        [Range(0f, 1f)] public float SignatureChance = 0.1f;

        public PatternRule Clone() => (PatternRule)MemberwiseClone();
    }

    [Serializable]
    public class RoundSpec
    {
        public float Bpm;
        public int Bars;
        public PatternRule Rule;
    }

    [Serializable]
    public class RoundResult
    {
        public int Perfect;
        public int Good;
        public int Miss;
        public bool Failed; // Miss >= FailMissThreshold (마라톤)

        public int Total => Perfect + Good + Miss;
        public bool IsFullPerfect => Total > 0 && Perfect == Total;
    }

    [Serializable]
    public class SessionState
    {
        public int RoundIndex;
        public int Level = 1;
        public int Lives;
    }

    [Serializable]
    public class GameResult
    {
        public string ModeId;
        public int Score;
        public int MaxCombo;
        public float Accuracy;
        public int Rounds;
        public uint Seed;
        public string Grade; // 기본모드: S/A/B/C
    }
}
