using UnityEngine;

// TitleScene: 터치하여 시작(오디오 잠금 해제) → 닉네임 → 메인 메뉴, 리더보드 패널
namespace ChoirOfMan
{
    public class TitleView : MonoBehaviour
    {
        [SerializeField] private GameModeConfig basicMode;
        [SerializeField] private GameModeConfig marathonMode;
        [SerializeField] private GameObject leaderboardPanel;

        public void OnTapToStart()
        {
            // TODO: 오디오 잠금 해제 후 닉네임 없으면 팝업, 있으면 메인 메뉴
        }

        public void OnClickBasic() => StartMode(basicMode);
        public void OnClickMarathon() => StartMode(marathonMode);

        private void StartMode(GameModeConfig mode)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.SelectedMode = mode;
            gm.LoadScene(SceneId.GameScene);
        }

        // ---------- 리더보드 패널 ----------

        public void OpenLeaderboard(string modeId)
        {
            if (leaderboardPanel != null) leaderboardPanel.SetActive(true);
            RefreshLeaderboard(modeId);
        }

        public async void RefreshLeaderboard(string modeId)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            LeaderboardResponse top = await gm.Leaderboard.FetchTop(modeId, 50);
            MyRankResponse me = await gm.Leaderboard.FetchMe(modeId);
            // TODO: null이면 "오프라인", 아니면 목록/내 순위 표시
        }
    }
}
