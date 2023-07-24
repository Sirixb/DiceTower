using UnityEngine;
using UnityEngine.Events;
using EasyUI.PickerWheelUI;
using System;
using DiceTower;
using DiceTowerNew.Analytics;

namespace DiceTowerNew
{
    public class TreasureRoomController : RoomBase<TreasureRoomData, TreasureRoomUI>
    {
        private ClientMsgSender _netSender;
        private Camera camera;
        private GameAssetsManager _assetManager;

        private PlayerRunData _playerRunData;
        private UnityAction<WheelPieceData> onSpinEndEventInController;

        public TreasureRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager, EventsNotifier eventsNotifier) : base(eventsNotifier)
        {
            _netSender = clientSender;
            this.camera = camera;
            _assetManager = assetManager;

            RoomMusic = Consts.IDs.Audio.MusicClip.M_StoreMenu;

            EventsNotifier.CreateEvent(this, GameEvent.OnEnterTreasureRoom);
            EventsNotifier.CreateEvent(this, GameEvent.OnTreasureRoomExit);
        }

        protected override void OnInitialized(PlayerRunData playerRunData, TreasureRoomData data)
        {
            Debug.Log("Treasure Room");
            //AudioManager.PlayMusic(Consts.IDs.Audio.SFXClip.SFX_VFX_GoldenAura_01); //Fix

            _playerRunData = playerRunData;

            RoomUI.RouletteController.onSpinEndEventResult += CheckRoomActivityStatus;

            _netSender.ReqTreasureRoomWheelPieces((result) =>
            {
                var pieces = new WheelPiece[result.Pieces.Length];

                for (int i = 0; i < result.Pieces.Length; i++)
                {
                    var pieceData = result.Pieces[i];

                    var label = pieceData.RewardTypeInfo.Name;

                    var spriteID = Consts.IDs.Sprite.GetRewardSpriteID(pieceData.RewardType, pieceData.RewardTypeInfo, pieceData.RewardValue, pieceData.Amount);

                    if (spriteID == "CO")
                    {
                        if (pieceData.Amount > 1)
                            spriteID = "CO_Double";
                    }

                    var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, spriteID);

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

                RoomUI.ChangeTitle("Treasure Roulette");
            });

            EventsNotifier.OnTriggerEvent(this, GameEvent.OnEnterTreasureRoom);
        }

        PersistentTopUIManager TopUI;

        private void CheckRoomActivityStatus(WheelPiece prize)
        {
            Debug.Log("Check Result" + prize.Label + prize.Data.Amount);

            if (TopUI == null)
            {
                TopUI = GameObject.FindObjectOfType<PersistentTopUIManager>(true);
            }

            RewardInfo reward = null;

            if (prize.Data.RewardType == RewardType.Currency)
            {
                reward = new CurrencyReward() { Amount = prize.Data.Amount, Type = CurrencyType.CO };

                if (prize.Data.Amount <= 2)
                {
                    AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Treasure_NormalReward);
                }
                else
                {
                    // TODO: here goes big reward.
                    AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Treasure_BigReward);
                }

                _netSender.ReqAddCurrency(CurrencyType.CO, prize.Data.Amount,(a)=> TopUI?.GetCurrency());

                _netSender.ReqPlayerRunData(req =>
                {
                    var auxQuantity = (reward as CurrencyReward).Amount;
                    var auxStartKeyBalance = req.RunData.RoomStartingCoins;

                    // Send the analytics
                    PlayfabAnalytics._instance.UpdateCommodity(
                        CommodityID.Coin,
                        TransactionType.Receive,
                        auxQuantity,
                        ("reward", "treasure_coins"),
                        startBalance: auxStartKeyBalance);
                });
            }
            else
            {
                reward = new EquipmentReward()
                {
                    Type = (EquipmentType)prize.Data.RewardTypeInfo.EnumValue,
                    Value = (SwordEquipment)prize.Data.RewardValue.EnumValue
                };

                // TODO: here goes big reward.
                AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Treasure_EquipmentReward);

                _netSender.ReqUnlockedEquipments(req =>
                {
                    var auxQuantity = 1;
                    var auxEndKeyBalance = req.UnlockedEquipment.Length;
                    var rewardEquipment = reward as EquipmentReward;

                    // Send the analytics
                    PlayfabAnalytics._instance.UpdateCommodity(
                        CommodityID.Equipment,
                        TransactionType.Receive,
                        auxQuantity,
                        ($"{rewardEquipment.Type.ToString()}_{rewardEquipment.Value.Name}", "treasure_equipment"),
                        startBalance: auxEndKeyBalance);
                });
            }

            //_netSender.ReqRandomReward(prize.Data.RewardType, prize.Data.Amount, (x) =>
            {
                OnRoomActivityFinished.Invoke(new TreasureRoomActivityResult()
                {
                    ActivityResultType = ActivityResultType.PlayerVictory,
                    Rewards = new RewardInfo[] { reward },
                    Label = prize.Label,
                    Icon = prize.Icon
                });
            }//);
        }

        protected override void OnClosed()
        {
            Debug.Log("Treasure Room Close");
            EventsNotifier.OnTriggerEvent(this, GameEvent.OnTreasureRoomExit);
            RoomUI?.ChangeTitle("Dice Tower");
            RoomUI.RouletteController.onSpinEndEventResult -= CheckRoomActivityStatus;
        }
    }
}