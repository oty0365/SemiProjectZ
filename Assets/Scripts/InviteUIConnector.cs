using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class InviteUIConnector : MonoBehaviour
{
    [SerializeField] private ButtonUI inviteButton;
    void Start()
    {
        inviteButton.OnClick += NetworkManager.Singleton.gameObject.GetComponent<SteamLobbyManager>().OpenInviteOverlay;
        
    }
    
}
