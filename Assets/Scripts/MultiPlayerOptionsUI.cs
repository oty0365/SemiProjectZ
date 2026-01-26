using UnityEngine;

public class MultiPlayerOptionsUI : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_InputField roomCode;
    private Animator _ani;
    private bool _isStarted = false;
    
    private void Start()
    {
        _ani = GetComponent<Animator>();
    }
    public void StartSelection()
    {
        if (_isStarted) return;
        _isStarted = true;
        _ani.SetTrigger("Start");
    }

    public void EndSelection()
    {
        if (!_isStarted) return;
        _isStarted = false;
        _ani.SetTrigger("End");
    }

    public string GetRoomCode() => roomCode.text;
}
