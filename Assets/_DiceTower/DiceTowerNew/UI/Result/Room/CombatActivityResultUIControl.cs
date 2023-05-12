using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatActivityResultUIControl : ActivityResultUIControlBase<CombatRoomResult>
    {
        [SerializeField] private CombatRoomResultUI _resultUI;

        public override void ShowResult(CombatRoomResult info, Action onContinue)
        {
            gameObject.SetActive(true);

            _resultUI.SetWin(info.IsPlayerWin);
            _resultUI.SetCoinPurseTotal(info.TotalCoins);
            _resultUI.SetHealthValue(info.TotalLife, info.PlayerMaxLife);
            _resultUI.SetLostCoins(info.LostCoins);


            var reward = info.Rewards.ElementAt(0);
            Debug.Log("Reward: " + reward.Type + ", EnumValue: " + reward.EnumValue + ", Amount: " + reward.Amount);
            // TODO: rewards
            //info.Rewards

            _resultUI.OnContinue = () =>
            {
                HideResults();
                onContinue();
            };
        }
    }
}
