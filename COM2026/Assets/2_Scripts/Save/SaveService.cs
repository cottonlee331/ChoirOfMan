using System.Collections.Generic;
using System;
using UnityEngine;

// 프로필 데이터와 저장
[Serializable]
public class PlayerProfile
{
    public string PlayerId;
    public string UserName;
    public string Nickname = "익명의토끼바라";
    public float BgmVolume = 1f;
    public float SfxVolume = 1f;
    public double LatencyOffsetMs;
    public int[] BestScore = {0,0,0};
    public List<string> EquippedCostumes = new List<string>();
}

/// PlayerPrefs에 프로필 JSON 저장 (WebGL은 IndexedDB)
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
            Profile.PlayerId = Guid.NewGuid().ToString("D");
            Save();
        }
        if (string.IsNullOrEmpty(Profile.UserName)){  
            GenerateUserName();
            Save();
        }
    }

    public void GenerateUserName(){
        string charPool = "ASDFGHJKLQWERTYUIOPZXCVBNMasdfghjklqwertyuiopzxcvbnm0123456789";
        var rng = new System.Random();
        char[] chars = new char[14];
        for(int i = 0; i<14; i++){
            if(i%5==4) chars[i] = '-';
            else chars[i] = charPool[rng.Next(0,charPool.Length)];
        }
        Profile.UserName = new string(chars);
    }

    public void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(Profile));
        PlayerPrefs.Save();
    }
}
