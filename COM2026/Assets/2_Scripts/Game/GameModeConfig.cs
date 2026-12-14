using UnityEngine;

[CreateAssetMenu(fileName = "GameModeConfig", menuName = "ChoirOfMan/Game Mode Config")]
public class GameModeConfig : ScriptableObject
{
    public string ModeId = "basic";
    public float ResultTime = 1.5f;

    [Header("BPM")]
    public int StartBpm = 93;
    public int BpmStep = 10;
    public int MaxBpm = 133;

    [Header("마디")]
    public int StartBars = 1;
    public int MaxBars = 4;

    [Header("진행")]
    public int RoundsPerLevel = 2;
    public int TotalLevels = 7;      // 기본모드 종료 레벨
    public int Lives = 3;            // 마라톤
    public int FailMissThreshold = 3;

    [Header("시드")]
    public SeedPolicy SeedPolicy = SeedPolicy.Fixed;
    public uint FixedSeed = 20261127;
}
