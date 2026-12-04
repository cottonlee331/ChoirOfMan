using System.Collections.Generic;
using System;

// 리듬 데이터 타입: 액션/노트/판정 enum, 패턴 구조, 시드 랜덤
/// 플레이어/선창이 치는 액션 3종
public enum BeatAction { LeftCup, RightCup, UpCup, DownCup, Clash, Idle }

/// 한 칸(반박)의 종류: 단타 또는 쉼
public enum NoteType { Rest, Hit }
public enum Judgement{ Perfect, Good, Miss }

/// 라운드 단계: 전환(1마디) → 선창(N마디) → 응답(N마디) → 결과(1초, dsp 일시정지)
public enum RoundPhase { Transition, Call, Response, Result }

/// 패턴의 한 칸. Type이 Rest면 Action은 무시.
[Serializable]
public struct NoteSlot
{
    public NoteType Type;
    public BeatAction Action;

    public static NoteSlot Rest(BeatAction action) => new NoteSlot { Type = NoteType.Rest, Action = action };
    public static NoteSlot Hit(BeatAction action) => new NoteSlot { Type = NoteType.Hit, Action = action };
}

/// 판정/연출용 단타 노트. Beat = 라운드(선창 또는 응답) 시작 기준 박 위치.
[Serializable]
public struct BeatNote
{
    public int SlotIndex;
    public float Beat;
    public NoteType Type;
    public BeatAction Action;

    public BeatNote(int slotIndex, float beat, NoteType type, BeatAction action)
    {
        SlotIndex = slotIndex;
        Beat = beat;
        Type = type;
        Action = action;
    }
}

/// N마디 패턴. 1마디 = 4박 = SlotsPerBar칸 (기본 8, 마라톤 최고 난이도만 16).
[Serializable]
public class BeatPattern{
    // 마디 당 박자 수
    public int SlotCount=>Slots.Length;
    public NoteSlot[] Slots = new NoteSlot[2];

    // 생성자
    public BeatPattern() { }
    public BeatPattern(int slotCount = 2){
        Slots = new NoteSlot[slotCount]; // 기본값 = Rest
    }

    public float SlotToBeat(int slotIndex) => slotIndex * 0.5f; // 0.5 == BeatsPerBar(4)/SlotsPerBar(8)

    /// 단타 칸만 뽑아서 BeatNote 목록으로 반환
    public List<BeatNote> GetNotes()
    {
        var hits = new List<BeatNote>();
        for (int i = 0; i < Slots.Length; i++)
        {
            if(Slots[i].Action!=BeatAction.Idle)
            hits.Add(new BeatNote(i, SlotToBeat(i),Slots[i].Type, Slots[i].Action));
        }
        return hits;
    }

    public BeatNote GetNoteByIndex(int idx){
        return new BeatNote(idx,SlotToBeat(idx),Slots[idx].Type,Slots[idx].Action);
    }
}

/// 플랫폼과 관계없이 같은 시드 = 같은 결과를 보장하는 xorshift32.
/// (System.Random은 런타임마다 구현이 다를 수 있어서 쓰지 않음)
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

    /// [0, 1)
    public float Value() => (NextUInt() >> 8) * (1f / 16777216f);

    /// [min, max)
    public int Range(int min, int max)
    {
        if (max <= min) return min;
        return min + (int)(NextUInt() % (uint)(max - min));
    }

    public bool Chance(float probability) => Value() < probability;
}
