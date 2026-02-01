using System;
using Steamworks;
using TMPro;
using UnityEngine;

public class MaxPlayerCountUI : MonoBehaviour
{
    private TextMeshProUGUI _playerCountTmp;

    private void Start()
    {
        _playerCountTmp = GetComponent<TextMeshProUGUI>();
        SetPlayerCount(SteamMatchmaking.GetNumLobbyMembers(SteamLobbyManager.CurrentLobbyID),SteamMatchmaking.GetLobbyMemberLimit(SteamLobbyManager.CurrentLobbyID));
    }

    public void SetPlayerCount(int current,int max)
    {
        _playerCountTmp.text = current+"/"+max;
    }
}
