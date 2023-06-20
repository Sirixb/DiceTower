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

        protected override void ShowResult(RunResult result, Action onContinue)
        {
            (this as IPopUp)?.Show();

            _ui.SetTotalCoinsObtained(result.TotalCoins);
            _ui.SetTotalEnemiesBeaten(result.TotalEnemiesBeaten);

            if(result.Rewards != null)
            {
                _ui.SetTotalEquipmentFound(AssetManager, result.Rewards);
            }

            _ui.OnContinue = () =>
            {
                //HideResults();
                (this as IPopUp)?.Hide(_isInstant: true);
                _ui.Clear();

                onContinue();
            };
        }
    }
}
