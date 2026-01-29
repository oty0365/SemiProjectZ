using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUIConnector : MonoBehaviour
{
    
    [SerializeField] private ButtonUI startButtonUI;
    [SerializeField] private ButtonUI inviteButtonUI;
    [SerializeField] private ButtonUI leaveButtonUI;
    [SerializeField] private MaxPlayerCountUI maxPlayerCountUI;

    [SerializeField] private StartButton startButton;
    private SteamLobbyManager _lobbyManager;

    private void Start()
    {
        _lobbyManager = NetworkManager.Singleton.gameObject.GetComponent<SteamLobbyManager>();
        inviteButtonUI.OnClick += _lobbyManager.OpenInviteOverlay;
        leaveButtonUI.OnClick += _lobbyManager.LeaveLobby;
        _lobbyManager.OnPlayerCountChange += maxPlayerCountUI.SetPlayerCount;
        _lobbyManager.OnHostChange += startButton.SetActive;
    }

    private void OnDestroy()
    {
        inviteButtonUI.OnClick -= _lobbyManager.OpenInviteOverlay;
        leaveButtonUI.OnClick -= _lobbyManager.LeaveLobby;
        _lobbyManager.OnPlayerCountChange -= maxPlayerCountUI.SetPlayerCount;
        _lobbyManager.OnHostChange -= startButton.SetActive;
    }
    
}
