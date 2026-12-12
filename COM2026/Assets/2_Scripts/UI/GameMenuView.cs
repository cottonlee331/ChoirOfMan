using UnityEngine;

// GameScene 오버레이: 일시정지 패널 + 결과 패널
namespace ChoirOfMan
{
    public class GameMenuView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject resultPanel;

        private GameResult _result;

        private void OnEnable()
        {
            if (session != null) session.OnGameEnd += ShowResult;
        }

        private void OnDisable()
        {
            if (session != null) session.OnGameEnd -= ShowResult;
        }

        // ---------- 일시정지 ----------

        public void OpenPause()
        {
            session?.Pause();
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void OnClickContinue()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            session?.Resume();
        }

        // ---------- 결과 ----------

        public void ShowResult(GameResult r)
        {
            _result = r;
            if (resultPanel != null) resultPanel.SetActive(true);
            // TODO: 점수, 최대 콤보, 정확도, 등급 표시
            SubmitScore();
        }

        private async void SubmitScore()
        {
            var gm = GameManager.Instance;
            if (gm == null || _result == null) return;

            // var req = new ScoreSubmitRequest
            // {
            //     playerId = gm.Save.Profile.PlayerId,
            //     nickname = gm.Save.Profile.Nickname,
            //     mode = _result.ModeId,
            //     score = _result.Score,
            //     maxCombo = _result.MaxCombo,
            //     accuracy = _result.Accuracy,
            //     rounds = _result.Rounds,
            //     seed = _result.Seed,
            //     clientVersion = Application.version
            // };
            // SubmitResponse res = await gm.Leaderboard.SubmitScore(req);
            // TODO: res == null → "오프라인" + 다시 시도 버튼, 아니면 순위 표시
        }

        // ---------- 공통 버튼 ----------

        public void OnClickRestart() => GameManager.Instance?.LoadScene(SceneId.GameScene);
        public void OnClickTitle() => GameManager.Instance?.LoadScene(SceneId.TitleScene);
    }
}
