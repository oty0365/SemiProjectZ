using Steamworks;
using Unity.Netcode;
using UnityEngine;

public class StartButton : MonoBehaviour
{
    private void Start()
    {
        SetActive(SteamLobbyManager.CurrentHostID);
    }

    public void SetActive(CSteamID steamID)
    {
        gameObject.SetActive(SteamUser.GetSteamID().Equals(steamID));
    }

    [ServerRpc(RequireOwnership = false)]
    public void RequestStartGameServerRpc()
    {
        if (!NetworkManager.Singleton.IsHost) return;
    }
}
