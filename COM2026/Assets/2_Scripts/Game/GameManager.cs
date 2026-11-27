using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChoirOfMan
{
    /// <summary>DontDestroyOnLoad 싱글턴: 선택 모드, 마지막 결과, 서비스 참조, 씬 전환</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private ApiConfig apiConfig;

        public GameModeConfig SelectedMode { get; set; }
        public GameResult LastResult { get; set; }
        public SaveService Save { get; private set; }
        public LeaderboardClient Leaderboard { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Save = new SaveService();
            Save.Load();
            Leaderboard = new LeaderboardClient(apiConfig, Save);
        }

        public void LoadScene(SceneId id)
        {
            SceneManager.LoadScene(ToSceneName(id));
        }

        private static string ToSceneName(SceneId id)
        {
            switch (id)
            {
                case SceneId.GameScene: return "MainGame"; // 현재 프로젝트의 Scenes/MainGame.unity
                default: return "TitleScene";             // TODO: 타이틀 씬 만들면 이름 맞추기
            }
        }
    }
}
