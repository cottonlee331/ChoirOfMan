using System;
using System.Collections;
using TMPro;
using Unity.Services.Leaderboards.Exceptions;
using UnityEngine;

public class GameMenuView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private MetronomeAudio metronome;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject resultPanel;

        [SerializeField] private GameObject[] resultOffObjs;

        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text detailText;
        [SerializeField] private GameObject NewRecordIndicator;

        [SerializeField] private GameObject submitWindow;
        [SerializeField] private TMP_Text submitTitle;
        [SerializeField] private TMP_Text submitDesc;
        [SerializeField] private GameObject[] submitButtonGroup = new GameObject[2];

        private GameResult _result;

        private void Awake(){
            for(int i = 0; i<resultOffObjs.Length; i++){
                resultOffObjs[i].SetActive(true);
            }
            resultPanel.SetActive(true);
            submitWindow.SetActive(false);
            NewRecordIndicator.SetActive(false);
            resultPanel.SetActive(false);
        }

        private void OnEnable(){
            if (session != null) session.OnGameEnd += ShowResult;
        }

        private void OnDisable(){
            if (session != null) session.OnGameEnd -= ShowResult;
        }

        // ---------- 결과 ----------

        private void ShowResult(GameResult r){
            for(int i = 0; i<resultOffObjs.Length; i++){
                resultOffObjs[i].SetActive(false);
            }
            _result = r;
            if (resultPanel != null) resultPanel.SetActive(true);
            StartCoroutine(ResultCoroutine(r));
        }

        private IEnumerator ResultCoroutine(GameResult r)
        {   
            bool isNewRecord = r.Score>GameManager.Instance.Save.Profile.BestScore[GameManager.Instance.Level];
            metronome.PlaySessionResultSFX();
            if(isNewRecord) NewRecordIndicator.SetActive(true);
            scoreText.text = r.Score.ToString();
            detailText.text = "";
            string level = "";
            switch(GameManager.Instance.Level){
                case 0: level = "Easy"; break;
                case 1: level = "Normal"; break;
                case 2: level = "Hard"; break;
            }
            yield return new WaitForSeconds(0.3f);
            metronome.PlaySessionResultSFX();
            detailText.text = $"MaxCombo: {r.MaxCombo}";

            yield return new WaitForSeconds(0.3f);
            metronome.PlaySessionResultSFX();
            detailText.text += $"\nLevel: {level}";

            yield return new WaitForSeconds(0.3f);
            metronome.PlaySessionResultSFX();
            detailText.text += $"\nAccuracy: {r.Accuracy:F2}";

            yield return new WaitForSeconds(0.3f);
            metronome.PlaySessionResultSFX();
            detailText.text += $"\nRounds: {r.Rounds}";
            
            if(isNewRecord) {
                yield return new WaitForSeconds(1f);
                metronome.PlaySessionResultSFX();
                submitWindow.SetActive(true);
                submitButtonGroup[1].SetActive(false);
                submitButtonGroup[0].SetActive(true);
                submitTitle.text = "신기록 달성!";
                submitDesc.text = "점수를 랭킹에 등록할까요?";
            }
        }

        public void OnSubmitButton(){
            submitDesc.text = "점수를 등록중입니다.";
            SubmitScore();
        }

        private async void SubmitScore()
        {
            var gm = GameManager.Instance;
            if (gm == null || _result == null) return;

            if(gm.Leaderboard == null) await gm.SetLeaderboard();
            try{
                await gm.Leaderboard.SubmitScore(_result.Score,gm.Level);
                submitTitle.text = "등록 성공!";
                submitDesc.text = "";
                metronome.PlaySessionResultSFX();
                submitButtonGroup[0].SetActive(false);
                submitButtonGroup[1].SetActive(true);
            }
            catch(LeaderboardsException e){
                submitTitle.text = "등록 실패";
                submitDesc.text = e.Reason.ToString()+"\n다시 시도할까요?";
            }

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

        public void Unpause() => Time.timeScale = 1f;

        public void OnClickRestart() => GameManager.Instance?.LoadScene(SceneId.GameScene);
        public void OnClickTitle() => GameManager.Instance?.LoadScene(SceneId.TitleScene);
    }