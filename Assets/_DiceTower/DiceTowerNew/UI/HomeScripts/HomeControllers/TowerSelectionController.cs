using DiceTowerNew;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerSelectionController : GameSystemBase
{

    [SerializeField] HeaderController headerController;
    public override void OnExit()
    {
        headerController.ShowLife();
    }


    public override void OnInit()
    {
        AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat);

        headerController.ShowKeys();
        Debug.Log("Try to save");
        NetSender?.SaveData();
    }
}
