using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class EquipmentUpgradeUI : GameSystemBase
    {
        [SerializeField] private List<Image> _ea;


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

        public override void OnExit()
        {

        }
    }
}
