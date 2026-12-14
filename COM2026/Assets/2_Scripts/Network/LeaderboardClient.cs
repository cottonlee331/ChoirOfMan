using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Exceptions;

public class LeaderboardClient {

    private readonly string[] BoardId = {"COM2026_Easy","COM2026_Normal","COM2026_Hard"};
    private GameManager gm;

    public async Task Init(){
        gm = GameManager.Instance;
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
    }

    public async Task SignInWithBackupCode(string code){
        AuthenticationService.Instance.SignOut();
        try{
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync("user"+code,code+"Aa1!");
            await AuthenticationService.Instance.GetPlayerNameAsync();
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
        int index = nickName.LastIndexOf('#');
        gm.Save.Profile.Nickname = index>0?nickName.Substring(0,index):nickName;
        gm.Save.Save();

        for(int i = 0; i<BoardId.Length; i++){
            try{
                var entry = await LeaderboardsService.Instance.GetPlayerScoreAsync(BoardId[i]);
                gm.Save.Profile.BestScore[i] = (int)Math.Floor(entry.Score);
            }
            catch(LeaderboardsException e) when (e.Reason == LeaderboardsExceptionReason.EntryNotFound){
                gm.Save.Profile.BestScore[i] = 0;
            }
            gm.Save.Save();
        }
        

        // TODO: HUD refresh
    }

    public async Task ChangeNickname(string newName){
        try{
            await AuthenticationService.Instance.UpdatePlayerNameAsync(newName);
            gm.Save.Profile.Nickname = newName;
            gm.Save.Save();
        }
        catch(Exception e){
            UnityEngine.Debug.LogError("닉네임 갱신 실패: "+e.Message);
        }
    }

    async public Task SubmitScore(int score, int level){
        if(level<BoardId.Length)
            await LeaderboardsService.Instance.AddPlayerScoreAsync(BoardId[level],score);
    }
}
