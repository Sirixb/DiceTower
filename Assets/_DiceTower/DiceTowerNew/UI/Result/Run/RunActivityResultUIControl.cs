using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class RunActivityResultUIControl : ActivityResultUIControlBase<RunActivityResultInfo>
    {
        [SerializeField] private RunActivityResultUI _ui;

        private void Awake()
        {
            _ui.Init();
        }

        public override void ShowResult(RunActivityResultInfo result, Action onContinue)
        {
            gameObject.SetActive(true);

            _ui.SetTotalCoinsObtained(result.TotalCoinsCollected);
            _ui.SetTotalEnemiesBeaten(result.TotalEnemiesBeaten);
            _ui.SetTotalEquipmentFound(null /*TODO*/);

            _ui.OnContinue = () =>
            {
                gameObject.SetActive(false);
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
                    var icon = GetIcon(allEquipment[i].EquipmentType);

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
