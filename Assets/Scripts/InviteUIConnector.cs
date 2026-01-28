using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUIConnector : MonoBehaviour
{
    [SerializeField] private ButtonUI startButton;
    [SerializeField] private ButtonUI inviteButton;
    [SerializeField] private ButtonUI leaveButton;
    [SerializeField] private MaxPlayerCountUI maxPlayerCountUI;

    private SteamLobbyManager _lobbyManager;

    private void Start()
    {
        _lobbyManager = NetworkManager.Singleton.gameObject.GetComponent<SteamLobbyManager>();
        inviteButton.OnClick += _lobbyManager.OpenInviteOverlay;
        leaveButton.OnClick += _lobbyManager.LeaveLobby;
        _lobbyManager.OnPlayerCountChange+=maxPlayerCountUI.SetPlayerCount;
        
    }
    
}
