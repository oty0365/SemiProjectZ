using Steamworks;
using UnityEngine;

public class MainUI : MonoBehaviour
{
    public void QuitGame()
    {
        #if UNITY_EDITOR
        SteamAPI.Shutdown();
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
