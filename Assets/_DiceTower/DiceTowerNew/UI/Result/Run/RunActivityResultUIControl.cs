using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class RunActivityResultUIControl : ActivityResultUIControlBase<RunResult>
    {
        [SerializeField] private RunActivityResultUI _ui;

        private void Awake()
        {
            _ui.Init();
        }

        public override void ShowResult(RunResult result, Action onContinue)
        {
            (this as IPopUp)?.Show();

            _ui.SetTotalCoinsObtained(result.TotalCoins);
            _ui.SetTotalEnemiesBeaten(result.TotalEnemiesBeaten);

            object a = result.Rewards != null && result.Rewards.Length > 0 ? result.Rewards.Length : null;

            _ui.SetTotalEquipmentFound(a /*TODO*/);

            _ui.OnContinue = () =>
            {
                //HideResults();
                (this as IPopUp)?.Hide(_isInstant: true);
                onContinue();
            };
        }

        private Sprite[] GetAllEquipmentFoundSprite(PlayerEquipment equipment)
        {
            if (equipment != null)
            {
                var allEquipment = equipment.GetAllEquipment();

                for (int i = 0; i < allEquipment.Length; i++)
                {
                    //--var icon = GetIcon(allEquipment[i].EquipmentType);

                    //allEquipment
                }
            }

            return null;
        }

        private Sprite GetIcon(EquipmentType equipType)
        {
            return null;
        }
    }
}
