using System.Diagnostics;


/// 시드 기반 패턴 생성기 (기획서 5장). MonoBehaviour가 아니라 에디터 테스트가 쉬움.
public class PatternGenerator
{
    private const int MaxRetry = 10;

    private readonly PatternLibrary _library;

    private BeatPattern _prevPattern;
    private int _previous;

    private int _consecutive = 1;

    public PatternGenerator(PatternLibrary library)
    {
        _library = library;
    }

    public BeatPattern Generate(RoundSpec spec, SeededRandom rng)
    {
        BeatPattern pattern = BuildOnce(spec,rng);
        int retryCount = 0;
        while(!IsValid(pattern)&&retryCount<=MaxRetry){
            pattern = BuildOnce(spec,rng);
            retryCount++;
        }
        _prevPattern = pattern;
        return pattern;
    }

    private BeatPattern BuildOnce(RoundSpec spec, SeededRandom rng) {
        // 전체 패턴 생성
        // 어색하다면 추후 박자별 패턴 생성 후 이어붙이는걸로
        BeatPattern pattern = new BeatPattern(spec.Bars*8); // 1마디에 8슬롯
        BeatPattern tmpPattern;
        int cnt = pattern.SlotCount;
        int tmpId;
        while(cnt>0){
            if(cnt==1) tmpId = _library.TryGet(1,rng,out tmpPattern);
            else tmpId = _library.TryGet(rng,out tmpPattern);

            if(tmpId==_previous){
                if(_consecutive==spec.MaxConsecutive) continue;
                _consecutive++;
            }
            else _consecutive = 1;
            for(int i = 0; i<tmpPattern.SlotCount; i++){
                pattern.Slots[pattern.SlotCount-cnt] = tmpPattern.Slots[i];
                cnt--;
            }
        }
        return pattern;
    }

    private bool IsValid(BeatPattern pattern){
        // TODO 5. 단타 수 >= Bars*2, 직전 패턴과 동일하지 않은지 검사
        bool valid = false;
        if(_prevPattern!=null && pattern.SlotCount==_prevPattern.SlotCount){
            for(int i = 0; i<pattern.SlotCount; i++){
                if(pattern.Slots[i].Action!=_prevPattern.Slots[i].Action) valid = true;
            }
        }
        if(!valid) return valid;
        valid = false;
        foreach(NoteSlot note in pattern.Slots){
            if(note.Type == NoteType.Hit) return true;
        }
        return valid;
    }
}
