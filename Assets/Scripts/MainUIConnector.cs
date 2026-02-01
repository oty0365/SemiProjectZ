using Steamworks;
using UnityEngine;

public class MainUIConnector : MonoBehaviour
{
    [SerializeField] private ButtonUI singlePlayerButton;
    [SerializeField] private ButtonUI multiPlayerButton;
    [SerializeField] private ButtonUI quitButton;

    [SerializeField] private MainUI mainUI;
    [SerializeField] private MultiPlayerOptionsUI multiPlayerOptionsUI;
    void Start()
    {
        multiPlayerButton.OnClick += multiPlayerOptionsUI.StartSelection;
        quitButton.OnClick += mainUI.QuitGame;
    }
    
}
