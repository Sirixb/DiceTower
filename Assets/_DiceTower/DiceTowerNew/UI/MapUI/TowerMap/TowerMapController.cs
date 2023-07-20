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

        public void OnInit(ClientMsgSender clientMsgSender, PoolManager poolManager)
        {
            _clientMsgSender = clientMsgSender;
            _poolManager = poolManager;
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
                _clientMsgSender.ReqAbortRun(
                    msg =>
                    {
                        backEventWithoutProgress?.Invoke();

                        _poolManager.DestroyPools();
                        Debug.Log("<color=brown>Tower was aborted successfully</color>");
                    });
            }
        }

        /// <summary>
        /// USED BY A BUTTON<br></br>
        /// Function used to abort the tower without the presence of any manager<br></br>
        /// NOTE: use a manager to abort the tower if possible
        /// </summary>
        public void AbortTowerByButton()
        {
            _clientMsgSender.ReqAbortRun(_msg => 
            {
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
        }
    }
}
