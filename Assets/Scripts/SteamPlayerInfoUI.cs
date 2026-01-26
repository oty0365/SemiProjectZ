using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SteamPlayerInfoUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerName;
    [SerializeField] private Image portrait;
    void Start()
    {
        playerName.text = SteamUserInfo.GetUserName();
        portrait.sprite = SteamUserInfo.GetPlayerAvatar();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
