using DiceTower;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

namespace DiceTowerNew
{
    public class TowerMapController : MonoBehaviour
    {
        [SerializeField] private TowerMapUI _mapUI;
        private TowerFloorInfo[] _roomsData;
        private ClientMsgSender _clientMsgSender;
        private PoolManager _poolManager;

        public Action<int, int, int> OnLoadRoom { get; set; }
        EventsNotifier EventsNotifier;

        public void OnInit(ClientMsgSender clientMsgSender, PoolManager poolManager, EventsNotifier eventsNotifier)
        {
            EventsNotifier = eventsNotifier;
            _clientMsgSender = clientMsgSender;
            _poolManager = poolManager;
            EventsNotifier.CreateEvent(this, GameEvent.OnLevelSelected);
        }

        public void BuildTower(S2C_ReqTower towerData)
        {
            _roomsData = towerData.TowerInfo.Floors;
            _mapUI.Init(_roomsData, OnRoomNodeClick);

            UpdateRoomTowerNodes(towerData.TowerInfo.CurrentFloor);

            _clientMsgSender.ReqPlayerRunData(msg =>
            {
                _clientMsgSender.ReqGetCurrency(result => 
                { 
                    PlayfabAnalytics._instance.UpdateRunStarted(
                        msg.RunData.RunID,
                        msg.RunData.Life,
                        result.Currency[CurrencyType.CO],
                        _roomsData, 
                        msg.RunData.HeroType,
                        msg.RunData.Equipment);
                });
            });
        }

        [SerializeField] int _lastFloor;
        public UnityEvent backEventWithProgress, backEventWithoutProgress;

        public void BackFromHere()
        {
            if (_lastFloor > 0)
            {
                backEventWithProgress?.Invoke();
            }
            else
            {
                AbortTowerByButton();
                backEventWithoutProgress?.Invoke();
            }
        }

        public void BankruptAbort()
        {
            AbortTowerByButton();
            backEventWithoutProgress?.Invoke();
        }

        /// <summary>
        /// USED BY A BUTTON<br></br>
        /// Function used to abort the tower without the presence of any manager<br></br>
        /// NOTE: use a manager to abort the tower if possible
        /// </summary>
        public void AbortTowerByButton()
        {
            _clientMsgSender.ReqAbortRun(abortResult =>
            {
                _clientMsgSender.ReqPlayerRunData(msg =>
                {
                    _clientMsgSender.ReqEndRun(endRunResult =>
                    {
                        var auxRunID = msg.RunData.RunID;
                        var auxEndedLife = msg.RunData.Life;
                        var auxCurrentCoins = msg.RunData.TotalCoins;

                        var clearedRoomsAmount = msg.RunData.ClearedRooms?.Where(x => x is not RoomType.None)?.Count() ?? 0;
                        var leftRoomsAmount = endRunResult.Result.TowerInfo.Floors.Sum(x => x.RoomTypes.Length) - clearedRoomsAmount;
                        var auxRooms = (Left: leftRoomsAmount, Cleared: clearedRoomsAmount);

                        var auxAccumulatedCurrencyMoves = (Spend: msg.RunData.TotalCoinsSpend, Earned: msg.RunData.TotalCoinsEarned);
                        var auxTowerFloorInfo = endRunResult.Result.TowerInfo.Floors;

                        var auxHeroType = msg.RunData.HeroType;
                        var auxPlayerEquipment = msg.RunData.Equipment;

                        var auxOutcomeType = msg.RunData.OutComeType;
                        var auxOutcome = msg.RunData.OutCome;
                        var auxClearedRooms = msg.RunData.ClearedRooms;

                        PlayfabAnalytics._instance.UpdateRunEnded(
                            auxRunID,
                            auxEndedLife,
                            auxCurrentCoins,
                            auxAccumulatedCurrencyMoves,
                            auxRooms,
                            auxTowerFloorInfo,
                            auxHeroType,
                            auxPlayerEquipment,
                            auxOutcomeType,
                            auxOutcome,
                            auxClearedRooms);
                    });
                });

                _poolManager.DestroyPools();
                Debug.Log("<color=brown>Tower was aborted successfully</color>");
            });
        }


        public void UpdateRoomTowerNodes(int currentFloor)
        {
            _lastFloor = currentFloor;
            _mapUI.UpdateNodeLockState(_roomsData, currentFloor);
        }

        private void OnRoomNodeClick(int floorIndex, int roomIndex)
        {
            StartCoroutine(OnRoomClickRoutine(floorIndex,roomIndex));
        }

        private IEnumerator OnRoomClickRoutine(int floorIndex, int roomIndex)
        {
            yield return null;
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_MenuClick);
            OnLoadRoom?.Invoke(floorIndex, roomIndex, PlayerPrefs.GetInt("Dungeon", 0));
            Debug.Log("Floor: " + floorIndex + ", Room: " + roomIndex + ", Type: " + _roomsData[floorIndex].RoomTypes[roomIndex]);
        }

        public void HideMap()
        {
            _mapUI.gameObject.SetActive(false);
        }

        public void ShowMap()
        {
            _mapUI.gameObject.SetActive(true);
            Debug.Log("Try to save data");
            _clientMsgSender.SaveData();
            _clientMsgSender.ReqGetCurrency((a) => {
                if (a.Currency[CurrencyType.CO] <= 0)
                {
                    _mapUI.PopupBankrupt.SetActive(true);
                }
            });
            if (_lastFloor == 2 )
            {
                EventsNotifier.OnTriggerEvent(this, GameEvent.OnLevelSelected);
            }
        }
    }
}
