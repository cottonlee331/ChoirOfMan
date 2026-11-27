using UnityEngine;

namespace ChoirOfMan
{
    [CreateAssetMenu(fileName = "GameModeConfig", menuName = "ChoirOfMan/Game Mode Config")]
    public class GameModeConfig : ScriptableObject
    {
        public string ModeId = "basic";

        [Header("BPM")]
        public int StartBpm = 90;
        public int BpmStep = 10;
        public int MaxBpm = 120;

        [Header("마디")]
        public int StartBars = 1;
        public int MaxBars = 4;

        [Header("진행")]
        public int RoundsPerLevel = 2;
        public int TotalLevels = 8;      // 기본모드 종료 레벨
        public int Lives = 3;            // 마라톤
        public int FailMissThreshold = 1;
        public int ClashUnlockLevel = 3;

        [Header("시드")]
        public SeedPolicy SeedPolicy = SeedPolicy.Fixed;
        public uint FixedSeed = 20261127;

        [Header("기본 패턴 규칙 (레벨에 따라 DifficultyController가 조정)")]
        public PatternRule BaseRule = new PatternRule();
    }
}
