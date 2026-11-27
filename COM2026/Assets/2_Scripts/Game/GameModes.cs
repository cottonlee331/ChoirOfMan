// 모드(기본/마라톤)와 난이도 진행
namespace ChoirOfMan
{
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

    /// <summary>기본모드: 목숨 없음, TotalLevels 다 돌면 종료 (약 4분 15초)</summary>
    public class BasicMode : GameModeBase
    {
        public BasicMode(GameModeConfig config, uint seed) : base(config, seed) { }

        public override bool IsFinished(SessionState s)
        {
            return s.RoundIndex >= Config.TotalLevels * Config.RoundsPerLevel;
        }
    }

    /// <summary>마라톤: 라운드 실패 시 목숨 -1, 0이면 종료</summary>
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

    /// <summary>
    /// 레벨업마다 BPM ↑ / 마디 ↑ 번갈아. 마디 상한 후에는 밀도 ↑와 번갈아.
    /// 마라톤 최고 난이도: BPM 140으로 내리고 16분 허용, 160까지 다시 상승.
    /// </summary>
    public class DifficultyController
    {
        private readonly GameModeConfig _config;
        private int _roundsInLevel;

        public int Level { get; private set; } = 1;
        public RoundSpec CurrentSpec { get; private set; }

        public DifficultyController(GameModeConfig config)
        {
            _config = config;
            CurrentSpec = new RoundSpec
            {
                Bpm = config.StartBpm,
                Bars = config.StartBars,
                Rule = config.BaseRule.Clone()
            };
            ApplyClashUnlock();
        }

        /// <summary>다음 라운드 스펙. RoundsPerLevel마다 LevelUp.</summary>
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
            Level++;
            // TODO: 짝/홀 레벨로 BPM ↑ / 마디(또는 밀도) ↑ 번갈아 적용
            // TODO: 마라톤 최고 난이도 진입 시 Bpm=140, Rule.AllowSixteenth=true
            ApplyClashUnlock();
        }

        private void ApplyClashUnlock()
        {
            if (Level < _config.ClashUnlockLevel) CurrentSpec.Rule.ClashRatio = 0f;
        }
    }
}
