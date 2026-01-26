using UnityEngine;
using Steamworks;

public class SteamManager : SingleMono<SteamManager>
{
    private bool _isInitialized = false;
    public bool IsInitialized => _isInitialized;

    protected override void Awake()
    {
        base.Awake();
        try
        {
            if (!SteamAPI.Init())
            {
                Debug.LogError("스팀 클라이언트가 실행 중이지 않거나 연결에 실패했습니다.");
                return;
            }
            _isInitialized  = true;
            string name = SteamFriends.GetPersonaName();
            Debug.Log($"스팀 로그인 성공! 환영합니다, {name}님.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"에러 발생: {e.Message}");
        }
    }

    private void OnApplicationQuit()
    {
        SteamAPI.Shutdown();
        _isInitialized = false;
    }

    private void Update()
    {
        if (!_isInitialized) return;
        SteamAPI.RunCallbacks();
    }
}