using System.Collections.Generic;
using System;
using UnityEngine;

// 프로필 데이터와 저장
namespace ChoirOfMan
{
    [Serializable]
    public class PlayerProfile
    {
        public string PlayerId;
        public string Nickname;
        public float BgmVolume = 0.8f;
        public float SfxVolume = 1f;
        public double LatencyOffsetMs;
        public int BestBasic;
        public int BestMarathon;
        public List<string> EquippedCostumes = new List<string>();
    }

    /// <summary>PlayerPrefs에 프로필 JSON 저장 (WebGL은 IndexedDB)</summary>
    public class SaveService
    {
        private const string Key = "com_profile";

        public PlayerProfile Profile { get; private set; } = new PlayerProfile();

        public void Load()
        {
            string json = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(json))
                Profile = JsonUtility.FromJson<PlayerProfile>(json) ?? new PlayerProfile();

            if (string.IsNullOrEmpty(Profile.PlayerId))
            {
                Profile.PlayerId = Guid.NewGuid().ToString("N");
                Save();
            }
        }

        public void Save()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Profile));
            PlayerPrefs.Save();
        }
    }
}
