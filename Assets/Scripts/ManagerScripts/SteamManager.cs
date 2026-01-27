using UnityEngine;
using Steamworks;

public class SteamManager : SingleMono<SteamManager>
{
    private bool _isInitialized = false;
    public bool IsInitialized => _isInitialized;
    
    private const uint APP_ID = 480;

    protected override void Awake()
    {
        base.Awake();
        if (SteamAPI.RestartAppIfNecessary((AppId_t)APP_ID))
        {
            Application.Quit();
            return;
        }

        try
        {
            if (!SteamAPI.Init())
            {
                Debug.LogError("스팀 클라이언트가 실행 중이지 않거나 연결에 실패했습니다.");
                _isInitialized = false;
                return;
            }

            _isInitialized = true;
            string name = SteamFriends.GetPersonaName();
            Debug.Log($"[Steam] 로그인 성공! 유저명: {name}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Steam] 치명적 에러 발생: {e.Message}");
            _isInitialized = false;
        }
    }

    private void Update()
    {
        if (!_isInitialized) return;
        
        SteamAPI.RunCallbacks();
    }

    private void OnApplicationQuit()
    {
        if (_isInitialized)
        {
            SteamAPI.Shutdown();
            _isInitialized = false;
            Debug.Log("[Steam] API 종료 완료.");
        }
    }
}