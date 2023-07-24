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

            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.BigPopupWindow);

            /*if (result.ActivityResultType == ActivityResultType.PlayerVictory)
            {
                //AudioManager.PlaySound(Consts.IDs.Audio.MusicClip.MX_Stinger_WinRun); //Here I go..
                //AudioManager.PlaySound(Consts.IDs.Audio.UIClip.BigPopupWindow); //Here I go..
            }
            else if(result.ActivityResultType == ActivityResultType.PlayerLose)
            {
                //AudioManager.PlaySound(Consts.IDs.Audio.MusicClip.MX_Stinger_LoseRun); //Here I go..
                //AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_RoomCompletedLoss); //Here I go..
            }*/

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
