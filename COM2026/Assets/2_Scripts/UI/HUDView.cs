using UnityEngine;

namespace ChoirOfMan
{
    public class HUDView : MonoBehaviour
    {
        // TODO: TMP_Text 등 UI 참조 (점수, 콤보, 목숨, 판정 팝업, 단계 표시)

        private ScoreSystem _score;
        private LifeSystem _life;

        public void Bind(ScoreSystem s, LifeSystem l)
        {
            _score = s;
            _life = l;
            if (_score != null) _score.OnChanged += Refresh;
            if (_life != null) _life.OnLivesChanged += _ => Refresh();
            Refresh();
        }

        private void OnDestroy()
        {
            if (_score != null) _score.OnChanged -= Refresh;
        }

        public void ShowJudgement(Judgement j)
        {
            // TODO: 판정 텍스트 팝업
        }

        public void ShowPhase(RoundPhase p)
        {
            // TODO: "들어봐" / "따라해!" 표시
        }

        private void Refresh()
        {
            // TODO: 점수/콤보/목숨 텍스트 갱신
        }
    }
}
