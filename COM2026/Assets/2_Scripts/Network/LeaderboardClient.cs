using System.Text;
using System;
using UnityEngine.Networking;
using UnityEngine;

// 리더보드 DTO와 REST 클라이언트
namespace ChoirOfMan
{
    // JsonUtility용 DTO. 필드명은 서버 JSON 키와 맞춤 (camelCase).

    [Serializable]
    public class ScoreSubmitRequest
    {
        public string playerId;
        public string nickname;
        public string mode;
        public int score;
        public int maxCombo;
        public float accuracy;
        public int rounds;
        public uint seed;
        public string clientVersion;
    }

    [Serializable]
    public class SubmitResponse
    {
        public int rank;
        public bool isNewBest;
    }

    [Serializable]
    public class LeaderboardEntry
    {
        public int rank;
        public string nickname;
        public int score;
        public int maxCombo;
    }

    /// <summary>JsonUtility는 최상위 배열을 못 읽어서 객체로 감쌈</summary>
    [Serializable]
    public class LeaderboardResponse
    {
        public LeaderboardEntry[] entries;
    }

    [Serializable]
    public class MyRankResponse
    {
        public int rank;
        public int score;
    }

    /// <summary>
    /// REST 리더보드 클라이언트. 실패하면 null 반환 → UI에서 "오프라인" 표시.
    /// </summary>
    public class LeaderboardClient
    {
        private readonly ApiConfig _config;
        private readonly SaveService _save;

        public LeaderboardClient(ApiConfig config, SaveService save)
        {
            _config = config;
            _save = save;
        }

        public async Awaitable<SubmitResponse> SubmitScore(ScoreSubmitRequest req)
        {
            string json = JsonUtility.ToJson(req);
            using (var www = new UnityWebRequest(Url("/api/scores"), UnityWebRequest.kHttpVerbPOST))
            {
                www.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                www.downloadHandler = new DownloadHandlerBuffer();
                www.SetRequestHeader("Content-Type", "application/json");
                return await Send<SubmitResponse>(www);
            }
        }

        public async Awaitable<LeaderboardResponse> FetchTop(string modeId, int limit)
        {
            using (var www = UnityWebRequest.Get(Url($"/api/leaderboard?mode={modeId}&limit={limit}")))
                return await Send<LeaderboardResponse>(www);
        }

        public async Awaitable<MyRankResponse> FetchMe(string modeId)
        {
            string playerId = _save != null ? _save.Profile.PlayerId : string.Empty;
            using (var www = UnityWebRequest.Get(Url($"/api/leaderboard/me?mode={modeId}&playerId={playerId}")))
                return await Send<MyRankResponse>(www);
        }

        private string Url(string path) => (_config != null ? _config.BaseUrl.TrimEnd('/') : string.Empty) + path;

        private async Awaitable<T> Send<T>(UnityWebRequest www) where T : class
        {
            www.timeout = _config != null ? _config.TimeoutSec : 5;
            var op = www.SendWebRequest();
            while (!op.isDone) await Awaitable.NextFrameAsync();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"[Leaderboard] {www.url} 실패: {www.error}");
                return null;
            }
            return JsonUtility.FromJson<T>(www.downloadHandler.text);
        }
    }
}
