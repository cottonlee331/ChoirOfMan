using System.Collections.Generic;
using System;

// 리듬 데이터 타입: 액션/노트/판정 enum, 패턴 구조, 시드 랜덤
namespace ChoirOfMan
{
    /// <summary>플레이어/선창이 치는 액션 3종</summary>
    public enum BeatAction
    {
        LeftCup,   // 왼손 컵으로 테이블 탁 (PC: F)
        RightCup,  // 오른손 컵으로 테이블 탁 (PC: J)
        Clash      // 양손 컵끼리 짠 (PC: Space)
    }

    /// <summary>한 칸(반박)의 종류: 단타 또는 쉼</summary>
    public enum NoteType
    {
        Rest,
        Hit
    }

    public enum Judgement
    {
        Perfect,
        Good,
        Miss
    }

    /// <summary>라운드 단계: 전환(1마디) → 선창(N마디) → 응답(N마디)</summary>
    public enum RoundPhase
    {
        Transition,
        Call,
        Response
    }

    /// <summary>패턴의 한 칸. Type이 Rest면 Action은 무시.</summary>
    [Serializable]
    public struct NoteSlot
    {
        public NoteType Type;
        public BeatAction Action;

        public static NoteSlot Rest => new NoteSlot { Type = NoteType.Rest };
        public static NoteSlot Hit(BeatAction action) => new NoteSlot { Type = NoteType.Hit, Action = action };
    }

    /// <summary>판정/연출용 단타 노트. Beat = 라운드(선창 또는 응답) 시작 기준 박 위치.</summary>
    [Serializable]
    public struct BeatNote
    {
        public int SlotIndex;
        public float Beat;
        public BeatAction Action;

        public BeatNote(int slotIndex, float beat, BeatAction action)
        {
            SlotIndex = slotIndex;
            Beat = beat;
            Action = action;
        }
    }

    /// <summary>
    /// N마디 패턴. 1마디 = 4박 = SlotsPerBar칸 (기본 8, 마라톤 최고 난이도만 16).
    /// </summary>
    [Serializable]
    public class BeatPattern
    {
        public const int BeatsPerBar = 4;

        public int Bars = 1;
        public int SlotsPerBar = 8;
        public NoteSlot[] Slots = new NoteSlot[8];

        public BeatPattern() { }

        public BeatPattern(int bars, int slotsPerBar = 8)
        {
            Bars = bars;
            SlotsPerBar = slotsPerBar;
            Slots = new NoteSlot[bars * slotsPerBar]; // 기본값 = Rest
        }

        public int TotalSlots => Bars * SlotsPerBar;

        public float SlotToBeat(int slotIndex) => slotIndex * (float)BeatsPerBar / SlotsPerBar;

        /// <summary>단타 칸만 뽑아서 BeatNote 목록으로 반환</summary>
        public List<BeatNote> GetHits()
        {
            var hits = new List<BeatNote>();
            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i].Type == NoteType.Hit)
                    hits.Add(new BeatNote(i, SlotToBeat(i), Slots[i].Action));
            }
            return hits;
        }
    }

    /// <summary>
    /// 플랫폼과 관계없이 같은 시드 = 같은 결과를 보장하는 xorshift32.
    /// (System.Random은 런타임마다 구현이 다를 수 있어서 쓰지 않음)
    /// </summary>
    public class SeededRandom
    {
        private uint _state;

        public SeededRandom(uint seed)
        {
            _state = seed == 0 ? 0x9E3779B9u : seed;
        }

        public uint NextUInt()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }

        /// <summary>[0, 1)</summary>
        public float Value() => (NextUInt() >> 8) * (1f / 16777216f);

        /// <summary>[min, max)</summary>
        public int Range(int min, int max)
        {
            if (max <= min) return min;
            return min + (int)(NextUInt() % (uint)(max - min));
        }

        public bool Chance(float probability) => Value() < probability;
    }
}
