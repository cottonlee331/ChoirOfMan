using System;
using System.Diagnostics;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Exceptions;

public class LeaderboardClient {

    private const string BoardId = "COM2026";
    private readonly GameManager gm;
    public LeaderboardClient(){
        gm = GameManager.Instance;
        Init();
    }

    private async void Init(){
        string code = gm.Save.Profile.UserName;
        
        await UnityServices.InitializeAsync();
        try{
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync("user"+code,code+"Aa1!");
            UnityEngine.Debug.Log("SignIn Success: "+code);
        }
        catch{
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            await AuthenticationService.Instance.AddUsernamePasswordAsync("user"+code,code+"Aa1!");
            await AuthenticationService.Instance.UpdatePlayerNameAsync(gm.Save.Profile.Nickname);
            UnityEngine.Debug.Log("New Account: "+code);
        }
        //SignInWithBackupCode("ZefD-SCnI-yQ6P");
        ChangeNickname("녹토마");
    }

    public async void SignInWithBackupCode(string code){
        AuthenticationService.Instance.SignOut();
        try{
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync("user"+code,code+"Aa1!");
            UnityEngine.Debug.Log("로그인 성공: "+code);
        }
        catch(AuthenticationException e){
            UnityEngine.Debug.LogError("인증 실패: "+e.Message);
        }
        catch(RequestFailedException e){
            UnityEngine.Debug.LogError("요청 실패: "+e.Message);
        }
        gm.Save.Profile.UserName = code;
        string nickName = AuthenticationService.Instance.PlayerName;
        int i = nickName.LastIndexOf('#');
        gm.Save.Profile.Nickname = i>0?nickName.Substring(0,i):nickName;
        gm.Save.Save();
        try{
            var entry = await LeaderboardsService.Instance.GetPlayerScoreAsync(BoardId);
            gm.Save.Profile.BestScore = (int)Math.Floor(entry.Score);
        }
        catch(LeaderboardsException e) when (e.Reason == LeaderboardsExceptionReason.EntryNotFound){
            gm.Save.Profile.BestScore = 0;
        }
        gm.Save.Save();

        // TODO: HUD refresh
    }

    public async void ChangeNickname(string newName){
        try{
            await AuthenticationService.Instance.UpdatePlayerNameAsync(newName);
            gm.Save.Profile.Nickname = newName;
            gm.Save.Save();
        }
        catch(Exception e){
            UnityEngine.Debug.LogError("닉네임 갱신 실패: "+e.Message);
        }
    }

    async void SubmitScore(int score){
        try{
            await LeaderboardsService.Instance.AddPlayerScoreAsync(BoardId,score);
        }
        catch(Exception e){
            UnityEngine.Debug.LogError("점수 제출 오류: "+e.Message);
        }
    }
}
