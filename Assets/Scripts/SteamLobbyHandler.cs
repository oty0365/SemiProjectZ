using System;
using System.Collections.Generic;
using Netcode.Transports;
using UnityEngine;
using Steamworks;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class SteamLobbyManager : SingleMono<SteamLobbyManager>
{
    public event Action<int, int> OnPlayerCountChange;
    public event Action<CSteamID> OnHostChange;
    
    protected Callback<LobbyCreated_t> LobbyCreated;
    protected Callback<LobbyEnter_t> LobbyEntered;
    protected Callback<GameLobbyJoinRequested_t> LobbyJoinRequested;
    protected Callback<LobbyChatUpdate_t> LobbyChatUpdate;
    
    public static CSteamID CurrentLobbyID;
    public static CSteamID CurrentHostID { get; private set; }

    protected override void Initialize()
    {
        LobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        LobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
        LobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnLobbyJoinRequested);
        LobbyChatUpdate = Callback<LobbyChatUpdate_t>.Create(OnLobbyChatUpdate);
    }

    public void CreateLobby()
    {
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 4);
        Debug.Log("로비 생성 요청 중...");
    }

    public void LeaveLobby()
    {
        SteamMatchmaking.LeaveLobby(CurrentLobbyID);
        SteamFriends.ClearRichPresence();
        CleanupNetwork();
        UnityEngine.SceneManagement.SceneManager.LoadScene("Title", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }
    
    public void OpenInviteOverlay()
    {
        if (CurrentLobbyID != CSteamID.Nil)
        {
            SteamFriends.ActivateGameOverlayInviteDialog(CurrentLobbyID);
        }
        else
        {
            Debug.LogWarning("로비가 생성되지 않았습니다.");
        }
    }
    
    private void OnLobbyJoinRequested(GameLobbyJoinRequested_t callback)
    {
        Debug.Log("로비 초대 수락됨");
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
            Debug.Log("이전 네트워크 연결을 종료합니다.");
        }
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }
    
    private void OnLobbyCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK) return;

        CurrentLobbyID = new CSteamID(callback.m_ulSteamIDLobby);
        SetLobbyRichPresence(isHost:true);
        NetworkManager.Singleton.StartHost();
        CurrentHostID = SteamMatchmaking.GetLobbyOwner(CurrentLobbyID);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby", UnityEngine.SceneManagement.LoadSceneMode.Single);
        
        Debug.Log("호스트 시작 및 로비 씬으로 이동");
    }
    private void OnLobbyEntered(LobbyEnter_t callback)
    {
        CurrentLobbyID = new CSteamID(callback.m_ulSteamIDLobby);
        CurrentHostID = SteamMatchmaking.GetLobbyOwner(CurrentLobbyID);
        bool isActualHost = (CurrentHostID == SteamUser.GetSteamID());

        MaxPlayersCountUpdate();
        CheckOwner();
        SetLobbyRichPresence(isActualHost);
        if (isActualHost) 
        {
            Debug.Log("내가 이 로비의 호스트입니다.");
            return; 
        }
        StartCoroutine(SetupClientConnection());
    }

    private void OnLobbyChatUpdate(LobbyChatUpdate_t callback)
    {
        var userId = new CSteamID(callback.m_ulSteamIDUserChanged);
        var name = SteamFriends.GetFriendPersonaName(userId);
        var stateChange = (EChatMemberStateChange)callback.m_rgfChatMemberStateChange;
    
        Debug.Log($"=== LobbyChatUpdate ===");
        Debug.Log($"변경된 유저: {name} ({userId.m_SteamID})");
        Debug.Log($"상태 변경: {stateChange}");
        
        CheckOwner();
        MaxPlayersCountUpdate();
    }

    private void CheckOwner()
    {
        var owner = SteamMatchmaking.GetLobbyOwner(CurrentLobbyID);
        
        if (owner != CurrentHostID || CurrentHostID == CSteamID.Nil)
        {
            Debug.Log($"호스트 상태 업데이트: {owner.m_SteamID}");
            CurrentHostID = owner;
            OnHostChange?.Invoke(owner);
        }
    }

    private void MaxPlayersCountUpdate()
    {
        var maxMembers = SteamMatchmaking.GetLobbyMemberLimit(CurrentLobbyID);
        var currentMembers = SteamMatchmaking.GetNumLobbyMembers(CurrentLobbyID);
        Debug.Log(currentMembers +"/"+ maxMembers);
        OnPlayerCountChange?.Invoke(currentMembers, maxMembers);
    }

    private System.Collections.IEnumerator SetupClientConnection()
    {
        CSteamID hostID = CSteamID.Nil;
        
        for (int i = 0; i < 10; i++)
        {
            hostID = SteamMatchmaking.GetLobbyOwner(CurrentLobbyID);
            if (hostID != CSteamID.Nil && hostID.m_SteamID != 0) break;
            yield return new WaitForSeconds(0.1f);
        }

        if (hostID == CSteamID.Nil)
        {
            Debug.LogError("호스트 ID를 찾을 수 없습니다.");
            yield break;
        }
        
        var transport = NetworkManager.Singleton.GetComponent<SteamNetworkingSocketsTransport>();
        if (transport != null)
        {
            transport.ConnectToSteamID = hostID.m_SteamID;
        }
        NetworkManager.Singleton.StartClient();
        Debug.Log($"클라이언트 접속 시도: 호스트 {hostID.m_SteamID}");
        
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }
    private void CleanupNetwork()
    {
        if (NetworkManager.Singleton == null ||
            !NetworkManager.Singleton.IsListening) return;
        Debug.Log("네트워크 종료");
        NetworkManager.Singleton.Shutdown();
    }
    
    private void SetLobbyRichPresence(bool isHost)
    {
        /*SteamFriends.SetRichPresence(
            "steam_display", "#Status_In_Lobby"
        );*/

        SteamFriends.SetRichPresence(
            "status",
            isHost ? "호스트로 대기 중" : "로비 참가 중"
        );
        
        if (isHost)
        {
            SteamFriends.SetRichPresence(
                "connect",
                $"steam://joinlobby/{480}/{CurrentLobbyID}/{SteamUser.GetSteamID()}"
            );
        }
    }
}