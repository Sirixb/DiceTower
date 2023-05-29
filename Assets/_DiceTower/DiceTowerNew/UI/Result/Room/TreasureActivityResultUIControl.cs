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
        [SerializeField] private NewEquipmentUI _resultUINewEquipment;
        private ClientMsgSender _sender;
        private int amount;
        private EquipmentReward newEquipment;
        private EquipmentReward newEquipmentBDInfo;
        bool isEquipPressed = false;
        bool isDiscardPressed = false;
        public void Init(ClientMsgSender sender)
        {
            _sender = sender;
        }

        public override void ShowResult(TreasureRoomActivityResult info, Action onContinue)
        {
            base.ShowResult(info, onContinue);

            RewardInfo rewardInfo = info.Rewards[0];
            if (rewardInfo is CurrencyReward currencyReward)
            {
                amount = currencyReward.Amount;
                _resultUI.OnContinue = onContinue;
            }
            else if (rewardInfo is EquipmentReward equipmentReward)
            {
                amount = 1;
                newEquipment = (EquipmentReward)rewardInfo;

                _sender.ReqNewEquipment(newEquipment.Type, newEquipment.Value, (newEquipmentBDInfo) =>
                            {
                                _resultUI.OnContinue = () => _resultUINewEquipment.ShowPopUp(newEquipmentBDInfo.Equipment);
                            });
                _resultUINewEquipment.OnEquip = () => SetEquip(onContinue); ;
                _resultUINewEquipment.OnDiscard = () => DiscardEquip(onContinue);
            }
            else
            {
                Debug.LogError("Unknown reward type!");
            }

            _resultUI.SetLabel(amount > 1 ? "You won " + '"' + info.Label + '"' : "You won a " + '"' + info.Label + '"');
            _resultUI.SetAmount(amount);
            _resultUI.SetIcon(info.Icon);
        }

        public void SetEquip(Action onContinue)
        {
            newEquipment.IsEquip = true;
            onContinue();
        }
        public void DiscardEquip(Action onContinue)
        {
            newEquipment.IsEquip = false;
            onContinue();
        }

    }
}
