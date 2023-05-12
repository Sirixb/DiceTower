using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class RunActivityResultUIControl : ActivityResultUIControlBase<RunActityResultInfo>
    {
        [SerializeField] private RunActivityResultUI _ui;

        private void Awake()
        {
            _ui.Init();
        }

        public override void ShowResult(RunActityResultInfo result, Action onContinue)
        {
            gameObject.SetActive(true);

            _ui.SetTotalCoinsObtained(result.RunData.TotalCoins);
            _ui.SetTotalEnemiesBeaten(result.RunData.TotalEnemiesBeaten);

            object a = result.RunData.RewardsObtained.Count > 0 ? result.RunData.RewardsObtained.Count : null;

            _ui.SetTotalEquipmentFound(a /*TODO*/);

            _ui.OnContinue = () =>
            {
                HideResults();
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
