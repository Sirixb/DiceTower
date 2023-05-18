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
            base.ShowResult(info, onContinue);

            _resultUI.SetWin(info.IsPlayerWin);
            _resultUI.SetCoinPurse(info.IsPlayerWin ? info.TotalCoins - info.CoinsObtained : info.TotalCoins + info.LostCoins);
            _resultUI.SetCoinPurseTotal(info.TotalCoins);
            _resultUI.SetHealthValue(info.TotalLife, info.RoomStartingLife);
            _resultUI.SetCoinResult(info.IsPlayerWin ? info.CoinsObtained : info.LostCoins);

            // test
            if (info.Rewards != null)
            {
                var reward = info.Rewards.ElementAt(0);

                if (reward is CurrencyReward)
                {
                    var currency = (reward as CurrencyReward);
                    Debug.Log("Reward: (Currency)" + currency.Type + ", Amount: " + currency.Amount);

                }
                else if (reward is EquipmentReward)
                {
                    var equip = (reward as EquipmentReward);
                    Debug.Log("Reward: (Equipment)" + equip.Type + ", EnumValue: " + equip.Value + ", Index: " + equip.Value.EnumValue);
                }
            }

            // TODO: rewards
            //info.Rewards

            _resultUI.OnContinue = () =>
            {
                //HideResults();
                onContinue();
            };
        }
    }
}
