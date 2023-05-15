using UnityEngine;
using UnityEngine.Events;
using EasyUI.PickerWheelUI;

namespace DiceTowerNew
{
    public class TreasureRoomController : RoomBase<TreasureRoomData, TreasureRoomUI>
    {
        private ClientMsgSender clientSender;
        private Camera camera;

        private PlayerRunData _playerRunData;
        private UnityAction<WheelPiece> onSpinEndEventInController;
        public TreasureRoomController(ClientMsgSender clientSender, Camera camera)
        {
            this.clientSender = clientSender;
            this.camera = camera;
        }



        protected override void OnInitialized(PlayerRunData playerRunData, TreasureRoomData data)
        {
            Debug.Log("Treasure Room");

            _playerRunData = playerRunData;

            RoomUI.RouletteController.onSpinEndEventResult += CheckRoomActivityStatus;

        }


        private void CheckRoomActivityStatus(WheelPiece prize)
        {

            Debug.Log("Check Result" + prize.Label + prize.Amount);

            RewardInfo reward = null;
            if (prize.rewardType == RewardType.Currency)
            {
                reward = new CurrencyReward() { Amount = prize.Amount, Type = DiceTower.Shared.CurrencyType.CO };
            }
            else
            {
                reward = new EquipmentReward() { Type = EquipmentType.Sword, Value = SwordEquipment.MasterSword };
            }



            OnRoomActivityFinished.Invoke(new TreasureRoomActivityResult()
            {
                IsPlayerWin = true,
                Label = prize.Label,
                Rewards = new RewardInfo[] { reward }
            });

        }

        protected override void OnClosed()
        {
            Debug.Log("Treasure Room Close");
            RoomUI.RouletteController.onSpinEndEventResult -= CheckRoomActivityStatus;
        }

    }
}