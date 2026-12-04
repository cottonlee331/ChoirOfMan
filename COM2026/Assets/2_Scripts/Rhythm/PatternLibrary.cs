using System;
using System.Collections.Generic;
using UnityEngine;

/// 수작업 시그니처 패턴 모음 (원작 컵타 리프 오마주)
[CreateAssetMenu(fileName = "PatternLibrary", menuName = "ChoirOfMan/Pattern Library")]
public class PatternLibrary : ScriptableObject
{
    public List<BeatPattern> Signatures = new List<BeatPattern>();

    /// 마디 수가 맞는 시그니처를 하나 고른다.
    public int TryGet(SeededRandom rng, out BeatPattern pattern){
        // TODO: Bars == bars 인 것들 중 rng로 하나 선택
        int idx = rng.Range(0,Signatures.Count);
        pattern = Signatures[idx];
        return idx;
    }
    public int TryGet(int slotCount, SeededRandom rng, out BeatPattern pattern){
        // TODO: Bars == bars 인 것들 중 rng로 하나 
        
        List<int> validIdx = new List<int>();
        foreach(var ptn in Signatures) if(ptn.SlotCount<=slotCount) validIdx.Add(Signatures.IndexOf(ptn));
        if(validIdx.Count==0) {
            pattern = null;
            return -1;
        }

        int idx = validIdx[rng.Range(0,validIdx.Count)];
        pattern = Signatures[idx];
        return idx;
    }
}
