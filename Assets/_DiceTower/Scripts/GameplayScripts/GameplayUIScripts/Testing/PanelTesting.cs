using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.GameplayScripts;
using UnityEngine;
using UnityEngine.UI;

public class PanelTesting : MapManager
{
    [SerializeField] private Button combatRoomButton;

    private void Start()
    {
        combatRoomButton.onClick.AddListener(() => base.SelectLevel(0,0));
    }

    public void SetState(bool state)
    {
        gameObject.SetActive(state);
    }
}
