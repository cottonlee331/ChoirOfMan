using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// TitleScene: 터치하여 시작(오디오 잠금 해제) → 닉네임 → 메인 메뉴, 리더보드 패널
namespace ChoirOfMan
{
    public class TitleView : MonoBehaviour
    {
        [SerializeField] private GameModeConfig basicMode;
        [SerializeField] private GameModeConfig marathonMode;
        [SerializeField] private GameObject leaderboardPanel;

        [SerializeField] private GameObject accountWindow;
        [SerializeField] private TMP_InputField accountField;
        [SerializeField] private TMP_Text accountCodeText;
        [SerializeField] private TMP_Text accountDescText;

        [SerializeField] private GameObject nickNameWindow;
        [SerializeField] private TMP_InputField nickNameField;
        [SerializeField] private TMP_Text nickNameDescText;

        [SerializeField] RectTransform[] titleObj = new RectTransform[2];
        [SerializeField] RectTransform levelObj;

        const float duration = 0.3f;
        const float dist = 700f;
        const float gap = 400f;
        private int level = 0;

        float levelOrgX;
        Coroutine levelCoroutine = null;

        private string accountCode;
        private string tmpNickname;

        void Start(){
            StartCoroutine(TitleCoroutine(titleObj[0],false));
            StartCoroutine(TitleCoroutine(titleObj[1],true));
            levelOrgX = levelObj.anchoredPosition.x;
            while(level != GameManager.Instance.Level) OnClickLevelRight();
        }

        public void OnClickMarathon() => StartMode(marathonMode);

        public void OnClickLevelRight(){
            if(level<2) level++;
            else return;
            if(levelCoroutine!=null){
                levelObj.anchoredPosition = new Vector2(-(level-1)*gap,levelObj.anchoredPosition.y);
                StopCoroutine(levelCoroutine);
            }
            levelCoroutine = StartCoroutine(LevelCoroutine(false));
            Debug.Log("Level: "+level);
        }
        public void OnClickLevelLeft(){
            if(0<level) level--;
            else return;
            if(levelCoroutine!=null){
                levelObj.anchoredPosition = new Vector2(-(level+1)*gap,levelObj.anchoredPosition.y);
                StopCoroutine(levelCoroutine);
            }
            levelCoroutine = StartCoroutine(LevelCoroutine(true));
            Debug.Log("Level: "+level);
        }

        private void StartMode(GameModeConfig mode)
        {
            StopAllCoroutines();
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.SelectedMode = mode;
            gm.Level = level;
            gm.LoadScene(SceneId.GameScene);
        }

        private IEnumerator TitleCoroutine(RectTransform obj, bool isReverse){
            float y = obj.anchoredPosition.y;
            float endX = obj.anchoredPosition.x;

            float elapsed = 0f;
            while (elapsed < duration){
                elapsed += Time.deltaTime;               // 일시정지(timeScale 0) 때 같이 멈춤
                float t = Mathf.Clamp01(elapsed / duration);
                float p = t * t;                         // square: 느리게 출발해서 가속
                
                if(isReverse)obj.anchoredPosition = new Vector2(Mathf.Lerp(endX + dist, endX, p), y);
                else obj.anchoredPosition = new Vector2(Mathf.Lerp(endX - dist, endX, p), y);
                yield return null;
            }
        }

        private IEnumerator LevelCoroutine(bool isReverse){
            float y = levelObj.anchoredPosition.y;
            levelOrgX = levelObj.anchoredPosition.x;
            
            float elapsed = 0f;
            while (elapsed < duration){
                elapsed += Time.deltaTime;               // 일시정지(timeScale 0) 때 같이 멈춤
                float t = Mathf.Clamp01(elapsed / duration);
                float p = t * t;                         // square: 느리게 출발해서 가속
                
                if(isReverse)levelObj.anchoredPosition = new Vector2(Mathf.Lerp(levelOrgX, levelOrgX+gap, p), y);
                else levelObj.anchoredPosition = new Vector2(Mathf.Lerp(levelOrgX, levelOrgX-gap, p), y);
                yield return null;
            }
            if(isReverse) levelOrgX += gap;
            else levelOrgX -= gap;
            levelCoroutine = null;
        }



        // ---------- 리더보드 패널 ----------

        public void OpenLeaderboard()
        {
            if (leaderboardPanel != null) leaderboardPanel.SetActive(true);
            if(GameManager.Instance.Leaderboard == null) GameManager.Instance.SetLeaderboard();
            accountWindow.SetActive(true);
            RefreshAccount();
            accountWindow.SetActive(false);
            nickNameWindow.SetActive(true);
            nickNameDescText.text = "최대여덟글자까지";
            nickNameWindow.SetActive(false);
            RefreshLeaderboard(GameManager.Instance.Level);
        }

        public async void RefreshLeaderboard(int level)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            //LeaderboardResponse top = await gm.Leaderboard.FetchTop(modeId, 50);
            //MyRankResponse me = await gm.Leaderboard.FetchMe(modeId);
            // TODO: null이면 "오프라인", 아니면 목록/내 순위 표시
        }

        public void OnCopyAccountCode(){
            GUIUtility.systemCopyBuffer = GameManager.Instance.Save.Profile.UserName;
        }

        public void OnAccountInputChange(string code) => accountCode = code;

        public async void OnLinkAccountButton(){
            accountField.SetTextWithoutNotify("");
            if(accountCode.Length!=GameManager.Instance.Save.Profile.UserName.Length) {
                accountDescText.text = "옳지 않은 코드 형식";
                return;
            }
            accountDescText.text = "계정 연결 시도중...";
            await GameManager.Instance.Leaderboard.SignInWithBackupCode(accountCode);
            accountDescText.text = "계정 연결 성공";
            RefreshAccount();
        }

        private void RefreshAccount()
        {
            accountCodeText.text = $"복구코드: {GameManager.Instance.Save.Profile.UserName}";
        }

        public void OnNicknameInputChange(string nickname) => tmpNickname = nickname;
        public async void OnChangeNicknameButton(){
            nickNameField.SetTextWithoutNotify("");
            if(tmpNickname.Length==0 || tmpNickname.Length>9) {
                nickNameDescText.text = "최소 1글자부터 가능합니다.";
                return;
            }
            nickNameDescText.text = "닉네임 변경 시도중...";
            await GameManager.Instance.Leaderboard.ChangeNickname(tmpNickname);
            nickNameDescText.text = "닉네임 변경 성공";
            RefreshLeaderboard(GameManager.Instance.Level);
        }
    }
}
