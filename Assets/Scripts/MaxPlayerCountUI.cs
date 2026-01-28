using System;
using TMPro;
using UnityEngine;

public class MaxPlayerCountUI : MonoBehaviour
{
    private TextMeshProUGUI _playerCountTmp;

    private void Start()
    {
        _playerCountTmp = GetComponent<TextMeshProUGUI>();
    }

    public void SetPlayerCount(int current,int max)
    {
        _playerCountTmp.text = current+"/"+max;
    }
}
