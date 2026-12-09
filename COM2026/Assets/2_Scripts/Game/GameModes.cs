// 모드(기본/마라톤)와 난이도 진행
/// <summary>모드별로 종료 조건과 라운드 실패 처리만 다름</summary>
public abstract class GameModeBase
{
    public GameModeConfig Config { get; }
    public uint Seed { get; }

    protected GameModeBase(GameModeConfig config, uint seed)
    {
        Config = config;
        Seed = seed;
    }

    public abstract bool IsFinished(SessionState s);

    public virtual void OnRoundEnd(RoundResult r, SessionState s)
    {
        s.RoundIndex++;
    }
}

/// 기본모드: 목숨 없음, TotalLevels 다 돌면 종료 (약 4분 15초)
public class BasicMode : GameModeBase
{
    public BasicMode(GameModeConfig config, uint seed) : base(config, seed) { }

    public override bool IsFinished(SessionState s)
    {
        return s.RoundIndex >= Config.TotalLevels * Config.RoundsPerLevel;
    }
}

/// 마라톤: 라운드 실패 시 목숨 -1, 0이면 종료
public class MarathonMode : GameModeBase
{
    public MarathonMode(GameModeConfig config, uint seed) : base(config, seed) { }

    public override bool IsFinished(SessionState s)
    {
        return s.Lives <= 0;
    }

    public override void OnRoundEnd(RoundResult r, SessionState s)
    {
        base.OnRoundEnd(r, s);
        // 목숨 차감은 GameSession이 LifeSystem으로 처리 후 s.Lives 동기화
    }
}

public class DifficultyController
{
    private readonly GameModeConfig _config;
    private int _roundsInLevel = 0;

    public int Level { get; private set; } = 1;
    public RoundSpec CurrentSpec { get; private set; }

    public DifficultyController(GameModeConfig config)
    {
        _config = config;
        CurrentSpec = new RoundSpec
        {
            Bpm = config.StartBpm,
            Bars = config.StartBars,
        };
        if(_config.ModeId != "basic") CurrentSpec.Bpm = _config.StartBpm + GameManager.Instance.Level*10;
    }

    /// 다음 라운드 스펙. RoundsPerLevel마다 LevelUp.
    public RoundSpec NextRound()
    {
        if (_roundsInLevel >= _config.RoundsPerLevel)
        {
            _roundsInLevel = 0;
            LevelUp();
        }
        _roundsInLevel++;
        return CurrentSpec;
    }

    private void LevelUp()
    {
        if(Level == _config.TotalLevels) return;
        Level++;
        if(CurrentSpec.Bars<_config.MaxBars) CurrentSpec.Bars *=2;
        else CurrentSpec.Bpm+=_config.BpmStep;
        if(_config.ModeId != "basic") CurrentSpec.Bpm = _config.StartBpm + GameManager.Instance.Level*10;
    }
}