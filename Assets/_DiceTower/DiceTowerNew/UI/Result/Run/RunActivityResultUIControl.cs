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
            gameObject.SetActive(true);

            _ui.SetTotalCoinsObtained(result.TotalCoins);
            _ui.SetTotalEnemiesBeaten(result.TotalEnemiesBeaten);

            if(result.Rewards != null)
            {
                _ui.SetTotalEquipmentFound(result.Rewards);
            }

            _ui.OnContinue = () =>
            {
                HideResults();
                onContinue();
            };
        }
    }
}
