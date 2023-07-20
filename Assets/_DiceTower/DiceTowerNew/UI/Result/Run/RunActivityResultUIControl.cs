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

            if(result.ActivityResultType == ActivityResultType.PlayerVictory)
            {
                AudioManager.PlaySound(Consts.IDs.Audio.UIClip.BigPopupWindow);
            }
            else if(result.ActivityResultType == ActivityResultType.PlayerLose)
            {

            }
            _ui.SetTotalCoinsObtained(result.TotalCoins);
            _ui.SetTotalEnemiesBeaten(result.TotalEnemiesBeaten);

            var equipmentRewards = result.Rewards?.Where(r => r is EquipmentReward)?.ToArray();
            if (equipmentRewards is not null and { Length: > 0})
            {
                _ui.SetTotalEquipmentFound(AssetManager, equipmentRewards);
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
