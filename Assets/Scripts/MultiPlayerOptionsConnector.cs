using Steamworks;
using UnityEngine;

public class MultiPlayerOptionsConnector : MonoBehaviour
{
    [SerializeField] private ButtonUI createPlayerButton;
    [SerializeField] private ButtonUI joinPlayerButton;
    [SerializeField] private ButtonUI quitButton;
    
    [SerializeField] private MultiPlayerOptionsUI multiPlayerOptionsUI;
    [SerializeField] private SteamLobbyManager lobbyManager; 
    void Start()
    {
        createPlayerButton.OnClick += lobbyManager.CreateLobby;
        quitButton.OnClick+=multiPlayerOptionsUI.EndSelection;
    }
}
