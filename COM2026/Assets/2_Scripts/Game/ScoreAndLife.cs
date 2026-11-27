using System;

// 점수/콤보와 목숨
namespace ChoirOfMan
{
    /// <summary>점수/콤보. 배율 = 1 + floor(콤보/10)*0.1 (최대 2.0)</summary>
    public class ScoreSystem
    {
        public const int PerfectScore = 100;
        public const int GoodScore = 50;
        public const int FullPerfectBonus = 500;

        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int MaxCombo { get; private set; }
        public int PerfectCount { get; private set; }
        public int GoodCount { get; private set; }
        public int MissCount { get; private set; }

        public event Action OnChanged;

        public float Multiplier => Math.Min(2f, 1f + (Combo / 10) * 0.1f);

        public float Accuracy
        {
            get
            {
                int total = PerfectCount + GoodCount + MissCount;
                return total == 0 ? 0f : (PerfectCount + GoodCount * 0.5f) / total;
            }
        }

        public void Add(Judgement j)
        {
            switch (j)
            {
                case Judgement.Perfect:
                    PerfectCount++;
                    Combo++;
                    Score += (int)(PerfectScore * Multiplier);
                    break;
                case Judgement.Good:
                    GoodCount++;
                    Combo++;
                    Score += (int)(GoodScore * Multiplier);
                    break;
                default:
                    MissCount++;
                    Combo = 0;
                    break;
            }
            if (Combo > MaxCombo) MaxCombo = Combo;
            OnChanged?.Invoke();
        }

        public void AddBonus(int amount)
        {
            Score += amount;
            OnChanged?.Invoke();
        }

        /// <summary>헛박 등</summary>
        public void BreakCombo()
        {
            Combo = 0;
            OnChanged?.Invoke();
        }
    }

    public class LifeSystem
    {
        public int Lives { get; private set; }

        public event Action<int> OnLivesChanged;
        public event Action OnDead;

        public LifeSystem(int lives)
        {
            Lives = lives;
        }

        public void LoseOne()
        {
            if (Lives <= 0) return;
            Lives--;
            OnLivesChanged?.Invoke(Lives);
            if (Lives == 0) OnDead?.Invoke();
        }
    }
}
