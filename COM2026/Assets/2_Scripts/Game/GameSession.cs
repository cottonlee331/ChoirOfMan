using System;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>
    /// GameScene 지휘자: 난이도 → 패턴 생성 → 라운드 실행 → 결과 반영 → 종료 판정.
    /// </summary>
    public class GameSession : MonoBehaviour
    {
        [SerializeField] private Conductor conductor;
        [SerializeField] private RoundSequencer sequencer;
        [SerializeField] private JudgementSystem judgement;
        [SerializeField] private PatternLibrary patternLibrary;
        [SerializeField] private GameModeConfig fallbackMode; // 에디터에서 GameScene 바로 실행할 때

        private GameModeBase _mode;
        private DifficultyController _difficulty;
        private PatternGenerator _generator;
        private SeededRandom _rng;
        private SessionState _state;

        public ScoreSystem Score { get; private set; }
        public LifeSystem Life { get; private set; }

        public event Action<GameResult> OnGameEnd;

        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            GameModeConfig config = GameManager.Instance != null && GameManager.Instance.SelectedMode != null
                ? GameManager.Instance.SelectedMode
                : fallbackMode;
            if (config == null) return;

            uint seed = ResolveSeed(config);
            if (config.ModeId == "marathon") _mode = new MarathonMode(config, seed);
            else _mode = new BasicMode(config, seed);

            _difficulty = new DifficultyController(config);
            _generator = new PatternGenerator(patternLibrary);
            _rng = new SeededRandom(seed);
            _state = new SessionState { Lives = config.Lives };
            Score = new ScoreSystem();
            Life = new LifeSystem(config.Lives);

            sequencer.OnRoundEnd += HandleRoundEnd;
            judgement.OnJudged += (note, j, err) => Score.Add(j);
            judgement.OnStray += Score.BreakCombo;

            // TODO: 2마디 카운트인 후 conductor.StartAt(...) → 첫 라운드
            PlayNextRound();
        }

        public void Pause()
        {
            // TODO: AudioListener.pause = true, 일시정지 패널 표시
        }

        public void Resume()
        {
            // TODO: 현재 라운드를 처음부터 재시작 (1마디 카운트인)
        }

        private void PlayNextRound()
        {
            RoundSpec spec = _difficulty.NextRound();
            BeatPattern pattern = _generator.Generate(spec, _rng);
            sequencer.PlayRound(spec, pattern);
        }

        private void HandleRoundEnd(RoundResult r)
        {
            if (r.IsFullPerfect) Score.AddBonus(ScoreSystem.FullPerfectBonus);
            if (r.Failed && _mode is MarathonMode) Life.LoseOne();
            _state.Lives = Life.Lives;
            _state.Level = _difficulty.Level;
            _mode.OnRoundEnd(r, _state);

            if (_mode.IsFinished(_state)) EndGame();
            else PlayNextRound();
        }

        private void EndGame()
        {
            sequencer.OnRoundEnd -= HandleRoundEnd;
            conductor.Stop();

            var result = new GameResult
            {
                ModeId = _mode.Config.ModeId,
                Score = Score.Score,
                MaxCombo = Score.MaxCombo,
                Accuracy = Score.Accuracy,
                Rounds = _state.RoundIndex,
                Seed = _mode.Seed,
                Grade = CalcGrade(Score.Accuracy)
            };
            if (GameManager.Instance != null) GameManager.Instance.LastResult = result;
            OnGameEnd?.Invoke(result);
        }

        private static uint ResolveSeed(GameModeConfig config)
        {
            switch (config.SeedPolicy)
            {
                case SeedPolicy.Fixed: return config.FixedSeed;
                case SeedPolicy.Daily: return uint.Parse(DateTime.UtcNow.ToString("yyyyMMdd"));
                default: return (uint)Environment.TickCount;
            }
        }

        private static string CalcGrade(float accuracy)
        {
            if (accuracy >= 0.95f) return "S";
            if (accuracy >= 0.85f) return "A";
            if (accuracy >= 0.70f) return "B";
            return "C";
        }
    }
}
