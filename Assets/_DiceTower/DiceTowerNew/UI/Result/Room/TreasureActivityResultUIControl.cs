using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class TreasureActivityResultUIControl : ActivityResultUIControlBase<TreasureRoomActivityResult>
    {
        [SerializeField] private TreasureRoomResultUI _resultUI;

        private int amount;
        protected override void ShowResult(TreasureRoomActivityResult info, Action onContinue)
        {
            base.ShowResult(info, onContinue);

            RewardInfo rewardInfo = info.Rewards[0];
            if (rewardInfo is CurrencyReward currencyReward)
            {
                amount = currencyReward.Amount;
            }
            else if (rewardInfo is EquipmentReward equipmentReward)
            {
                amount = 1;
            }
            else
            {
                Debug.LogError("Unknown reward type!");
            }

            _resultUI.SetLabel(amount > 1 ? "You won " + '"'+info.Label+'"' : "You won a " + '"'+info.Label+'"');
            _resultUI.SetAmount(amount);
            _resultUI.SetIcon(info.Icon);

            _resultUI.OnContinue = onContinue;
        }
    }
}
