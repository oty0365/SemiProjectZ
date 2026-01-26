using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class InviteUIConnector : MonoBehaviour
{
    [SerializeField] private Button inviteButton;
    void Start()
    {
        inviteButton.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.gameObject.GetComponent<SteamLobbyManager>().OpenInviteOverlay();
        });
    }
    
}
