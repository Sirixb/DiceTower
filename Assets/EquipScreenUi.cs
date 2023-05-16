using System.Collections;
using System.Collections.Generic;
using DiceTowerNew;
using UnityEngine;

namespace DiceTower
{
    public class EquipScreenUi : GameSystemBase
    {

        public override void OnInit()
        {
            Debug.Log("Upgrade Screen");
        }

        public override void OnExit()
        {

        }

        public void GoToUpgrade()// This Method is called from the editor
        {
            ScreenManager.GoTo(ScreenCategory.Upgrade);
        }

    }

}
