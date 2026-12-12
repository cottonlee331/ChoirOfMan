using System.Collections;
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
        [SerializeField] RectTransform[] titleObj = new RectTransform[2];
        [SerializeField] RectTransform levelObj;

        const float duration = 0.3f;
        const float dist = 700f;
        const float gap = 400f;
        private int level = 0;

        float levelOrgX;
        Coroutine levelCoroutine = null;

        void Start(){
            StartCoroutine(TitleCoroutine(titleObj[0],false));
            StartCoroutine(TitleCoroutine(titleObj[1],true));
            levelOrgX = levelObj.anchoredPosition.x;
        }
        public void OnTapToStart()
        {
            // TODO: 오디오 잠금 해제 후 닉네임 없으면 팝업, 있으면 메인 메뉴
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

        public void OpenLeaderboard(string modeId)
        {
            if (leaderboardPanel != null) leaderboardPanel.SetActive(true);
            RefreshLeaderboard(modeId);
        }

        public async void RefreshLeaderboard(string modeId)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            //LeaderboardResponse top = await gm.Leaderboard.FetchTop(modeId, 50);
            //MyRankResponse me = await gm.Leaderboard.FetchMe(modeId);
            // TODO: null이면 "오프라인", 아니면 목록/내 순위 표시
        }
    }
}
