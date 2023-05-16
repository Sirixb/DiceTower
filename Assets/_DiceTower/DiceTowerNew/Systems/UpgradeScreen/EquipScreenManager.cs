using System.Collections;
using System.Collections.Generic;
using DiceTowerNew;
using UnityEngine;

namespace DiceTower
{
    public class EquipScreenManager : GameSystemBase
    {
        public override void OnInit()
        {
            NetSender.ReqUnlockedEquipments(S2C_ReqUnlockedEquipments);
        }

        private void S2C_ReqUnlockedEquipments(S2C_ReqUnlockedEquipments msg)
        {

        }

        public void OnUpgradeItem(EquipmentType type, AbstractEnum value)
        {
            NetSender.ReqUpgradeEquipment(type, value, (msg) =>
            {

            });
        }

        private void OnCloseScreen()
        {
            ScreenManager.GoTo(ScreenCategory.Home);
        }

        public override void OnExit()
        {

        }
    }

}
