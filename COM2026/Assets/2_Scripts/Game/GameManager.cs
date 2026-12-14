using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

///DontDestroyOnLoad 싱글턴: 선택 모드, 마지막 결과, 서비스 참조, 씬 전환
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private ApiConfig apiConfig;

    public GameModeConfig SelectedMode { get; set; }
    public GameResult LastResult { get; set; }
    public SaveService Save { get; private set; }
    public LeaderboardClient Leaderboard { get; private set; }
    public int Level {get; set;}

    public AudioMixer Mixer =>mixer;
    [SerializeField] private AudioMixer mixer;
    public AudioMixerGroup bgmGroup;
    public AudioMixerGroup sfxGroup;
    const string BgmParam = "BgmVolume";   // 믹서에서 Expose한 이름과 동일해야 함
    const string SfxParam = "SfxVolume";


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
    }

    public async Task SetLeaderboard(){
        Leaderboard = new LeaderboardClient();
        await Leaderboard.Init();
    }

    public void LoadScene(SceneId id)
    {
        SceneManager.LoadScene(ToSceneName(id));
    }

    private static string ToSceneName(SceneId id){
        switch (id){
            case SceneId.GameScene: return "MainGame"; // 현재 프로젝트의 Scenes/MainGame.unity
            default: return "Title";
        }
    }
}
