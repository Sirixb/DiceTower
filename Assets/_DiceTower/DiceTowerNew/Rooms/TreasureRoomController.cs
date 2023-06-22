using UnityEngine;
using UnityEngine.Events;
using EasyUI.PickerWheelUI;
using System;
using DiceTower;

namespace DiceTowerNew
{
    public class TreasureRoomController : RoomBase<TreasureRoomData, TreasureRoomUI>
    {
        private ClientMsgSender _netSender;
        private Camera camera;
        private GameAssetsManager _assetManager;

        private PlayerRunData _playerRunData;
        private UnityAction<WheelPieceData> onSpinEndEventInController;

        public TreasureRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager)
        {
            _netSender = clientSender;
            this.camera = camera;
            _assetManager = assetManager;
        }

        protected override void OnInitialized(PlayerRunData playerRunData, TreasureRoomData data)
        {
            Debug.Log("Treasure Room");

            _playerRunData = playerRunData;

            RoomUI.RouletteController.onSpinEndEventResult += CheckRoomActivityStatus;

            _netSender.ReqTreasureRoomWheelPieces((result) =>
            {
                var pieces = new WheelPiece[result.Pieces.Length];

                for (int i = 0; i < result.Pieces.Length; i++)
                {
                    var pieceData = result.Pieces[i];

                    var label = "str";

                    var spriteID = "";  //Consts.IDs.Sprite.GetRewardSpriteID(x.Reward, prize.Data.Amount);

                    var icon = default(Sprite); //_assetManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, spriteID);
                 
                    pieces[i] = new WheelPiece 
                    { 
                        Data = pieceData,
                        Icon = icon,
                        Label = label,
                        Index = 0,
                        Weight = 0
                    };
                }

                RoomUI.RouletteController.Init(pieces); // 6 pieces
                RoomUI.TreasureResult.Init(_netSender, _assetManager);
            });
        }

        private void CheckRoomActivityStatus(WheelPiece prize)
        {
            Debug.Log("Check Result" + prize.Label + prize.Data.Amount);

            //RewardInfo reward = null;
            //if (prize.rewardType == RewardType.Currency)
            //{
            //    reward = new CurrencyReward() { Amount = prize.Amount, Type = CurrencyType.CO };
            //}
            //else
            //{
            //    var typeIndex = UnityEngine.Random.Range(0, Enum.GetNames(typeof(EquipmentType)).Length);
            //    var value = Utils.GetEquipmentValue((EquipmentType)typeIndex, );


            //    reward = new EquipmentReward() { Type = (EquipmentType)typeIndex, Value = (SwordEquipment)2 };
            //}

            _netSender.ReqRandomReward(prize.Data.RewardType, prize.Data.Amount, (x) =>
            {
                OnRoomActivityFinished.Invoke(new TreasureRoomActivityResult()
                {
                    ActivityResultType = ActivityResultType.PlayerVictory,
                    Rewards = new RewardInfo[] { x.Reward },
                    Label = prize.Label,
                    Icon = prize.Icon 
                });
            });
        }

        protected override void OnClosed()
        {
            Debug.Log("Treasure Room Close");
            RoomUI.RouletteController.onSpinEndEventResult -= CheckRoomActivityStatus;
        }
    }
}