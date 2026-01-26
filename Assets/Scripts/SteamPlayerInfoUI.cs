using UnityEngine;
using UnityEngine.UI;

public class SteamPlayerInfoUI : MonoBehaviour
{
    [SerializeField] private Image portrait;
    void Start()
    {
        portrait.sprite = SteamUserInfo.GetPlayerAvatar();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
