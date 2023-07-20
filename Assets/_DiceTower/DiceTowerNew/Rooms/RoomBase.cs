using DiceTower;
using DiceTowerNew.Analytics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public interface IRoomBase
    {
        string RoomMusic { get; }
        RoomUIBase UI { get; }
        void OnClosed();
        public void OnInitialized(PlayerRunData runData, IRoomBaseData data, PoolManager poolManager, Canvas canvasRoom, Action<ActivityResult> onRoomActivityFinish);
        void Update();
    }

    public abstract class RoomBase<T, UI> : IRoomBase 
        where T : class, IRoomBaseData 
        where UI : RoomUIBase
    {
        /// <summary>Notifies to the Gameplay Manager, and all the others possible listeners, that the current room activity is finished.</summary>
        protected Action<ActivityResult> OnRoomActivityFinished { get; private set; }

        private PoolManager _poolManager;
        protected Canvas CanvasRoom { get; private set; }
        private UI _roomUI;
        private T _roomData;

        protected PoolManager PoolManager => _poolManager;
        RoomUIBase IRoomBase.UI => _roomUI;

        public string RoomMusic { get; protected set; }

        /// <summary>
        /// </summary>
        public EventsNotifier EventsNotifier{ get; private set; }
        public T RoomData => _roomData;

        public UI RoomUI
        {
            get
            {
                if (_roomUI == null)
                {
                    _roomUI = _poolManager.Spawn<UI>(PoolType.RoomUIPool, Consts.IDs.GetUIObjectID<UI>(), CanvasRoom.transform.position, CanvasRoom.transform);
                }

                return _roomUI;
            }
        }

        public RoomBase(EventsNotifier eventNotifier)
        {
            EventsNotifier = eventNotifier;
        }

        public virtual void Update() { }

        void IRoomBase.OnInitialized(PlayerRunData runData, IRoomBaseData data, PoolManager poolManager, Canvas canvasRoom, Action<ActivityResult> onRoomActivityFinish)
        {
            _roomData = (T)data;
            OnRoomActivityFinished = onRoomActivityFinish;

            CanvasRoom = canvasRoom;
            _poolManager = poolManager;

            RoomUI.OnInitialize();

            if (!string.IsNullOrEmpty(RoomMusic))
            {
                AudioManager.PlayMusic(RoomMusic, true);
            }

            OnInitialized(runData, (T)data);
        }

        protected abstract void OnInitialized(PlayerRunData runData, T data);

        protected void CheckRoomRewards(S2C_ReqRoomResult msg, ClientMsgSender clientSender, Func<bool> aditionalPredicate = null) 
        {
            if (msg.ResultInfo.ActivityResultType is not ActivityResultType.None and not ActivityResultType.InProccess)
            {
                if (msg.ResultInfo.ActivityResultType is ActivityResultType.PlayerVictory || aditionalPredicate != null ? aditionalPredicate.Invoke() : false)
                {
                    var equipmentsReward = msg.ResultInfo.Rewards
                        ?.Where(x => x is EquipmentReward)
                        ?.Select(x => x as EquipmentReward)
                        ?.ToArray();

                    var coinsReward = msg.ResultInfo.Rewards
                        ?.Where(x => x is CurrencyReward)
                        ?.Select(x => x as CurrencyReward)
                        ?.ToArray();

                    var isAbleToUnlockEquipments = equipmentsReward is not null and { Length: > 0 } && equipmentsReward.Any(x => x.WasUnlockedRecently);
                    var isAbleToUnlockCoins = coinsReward is not null and { Length: > 0 } && coinsReward.Any(x => x.Amount > 0);
                    var isUsingSharedTransactionID = isAbleToUnlockEquipments && isAbleToUnlockCoins;

                    // If there is an equipment reward, it will send the analytics
                    if (isAbleToUnlockEquipments)
                    {
                        clientSender.ReqUnlockedEquipments(req =>
                        {
                            var equipmentsRecentUnlocked = equipmentsReward.Where(x => x.WasUnlockedRecently)?.ToArray();
                            var previousBalance = req.UnlockedEquipment.Length - equipmentsRecentUnlocked?.Length ?? 0;

                            if (equipmentsRecentUnlocked is not null or { Length: > 0 })
                            {
                                foreach (var item in equipmentsRecentUnlocked)
                                {
                                    // Check if there is more than one equipment to unlock or if the call is using a shared transaction ID
                                    var isMoreThanOneEquipment =
                                        isUsingSharedTransactionID
                                        ? true
                                        : equipmentsRecentUnlocked?.Length > 1
                                          && Array.IndexOf(equipmentsRecentUnlocked, item) < equipmentsRecentUnlocked.Length - 1;

                                    var auxQuantity = 1;
                                    var auxEndKeyBalance = previousBalance + 1;
                                    previousBalance += 1;

                                    // Send the analytics
                                    PlayfabAnalytics._instance.UpdateCommodity(
                                        CommodityID.Equipment,
                                        TransactionType.Receive,
                                        auxQuantity,
                                        ($"{item.Type.ToString()}_{item.Value.Name}", "reward_equipment"),
                                        !isMoreThanOneEquipment,
                                        endBalance: auxEndKeyBalance);

                                }
                            }
                        });
                    }

                    // If threre is a coin reward, it will send the analytics
                    if (isAbleToUnlockCoins)
                    {
                        clientSender.ReqPlayerRunData(req =>
                        {
                            var auxQuantity = coinsReward.Sum(x => x.Amount);
                            var auxStartKeyBalance = req.RunData.RoomStartingCoins;

                            // Send the analytics
                            PlayfabAnalytics._instance.UpdateCommodity(
                                CommodityID.Coin,
                                TransactionType.Receive,
                                auxQuantity,
                                ("reward", "reward_coins"),
                                isUsingSharedTransactionID,
                                startBalance: auxStartKeyBalance);
                        });
                    }
                }

                OnRoomActivityFinished.Invoke(msg.ResultInfo);
            }
        }

        /// <summary>Clean and close room's resources.</summary>
        void IRoomBase.OnClosed()
        {
            OnClosed();

            // TODO: don't destroy, reuse
            GameObject.Destroy(_roomUI.gameObject);
            _roomUI = default;
            // Clear resources.
        }

        protected abstract void OnClosed();
    }
}