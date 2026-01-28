using System;
using System.Collections.Generic;
using Netcode.Transports;
using UnityEngine;
using Steamworks;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class SteamLobbyManager : MonoBehaviour
{
    public event Action<int, int> OnPlayerCountChange;
    public event Action<CSteamID> OnHostChange;
    
    protected Callback<LobbyCreated_t> LobbyCreated;
    protected Callback<LobbyEnter_t> LobbyEntered;
    protected Callback<GameLobbyJoinRequested_t> LobbyJoinRequested;
    protected Callback<LobbyChatUpdate_t> LobbyChatUpdate;
    
    public static CSteamID CurrentLobbyID;
    public static CSteamID CurrentHostID { get; private set; }

    private void Awake()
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
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }
    
    private void OnLobbyCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK) return;

        CurrentLobbyID = new CSteamID(callback.m_ulSteamIDLobby);
        NetworkManager.Singleton.StartHost();
        CurrentHostID = SteamMatchmaking.GetLobbyOwner(CurrentLobbyID);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby", UnityEngine.SceneManagement.LoadSceneMode.Single);
        
        Debug.Log("호스트 시작 및 로비 씬으로 이동");
    }
    private void OnLobbyEntered(LobbyEnter_t callback)
    {
        CurrentLobbyID = new CSteamID(callback.m_ulSteamIDLobby);
        CurrentHostID = SteamMatchmaking.GetLobbyOwner(CurrentLobbyID);
        MaxPlayersCountUpdate();
        if (NetworkManager.Singleton.IsServer) return;
        StartCoroutine(SetupClientConnection());
    }

    private void OnLobbyChatUpdate(LobbyChatUpdate_t callback)
    {
        var userId = new CSteamID(callback.m_ulSteamIDUserChanged);
        var name = SteamFriends.GetFriendPersonaName(userId);
        var owner = SteamMatchmaking.GetLobbyOwner(CurrentLobbyID);
        Debug.Log(owner.m_SteamID);
        Debug.Log(CurrentHostID.m_SteamID);
        if (owner != CurrentHostID)
        {

            CurrentHostID = owner;
            OnHostChange?.Invoke(owner);
        }
        MaxPlayersCountUpdate();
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
            if (hostID.m_SteamID != 0) break;
            yield return new WaitForSeconds(0.1f);
        }

        if (hostID.m_SteamID == 0)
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
        if (NetworkManager.Singleton.IsClient)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby", UnityEngine.SceneManagement.LoadSceneMode.Single);
        }
    }
    private void CleanupNetwork()
    {
        if (NetworkManager.Singleton == null ||
            !NetworkManager.Singleton.IsListening) return;
        Debug.Log("네트워크 종료");
        NetworkManager.Singleton.Shutdown();
    }
}