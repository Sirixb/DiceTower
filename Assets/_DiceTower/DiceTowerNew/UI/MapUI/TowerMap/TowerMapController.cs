using DiceTower;
using System;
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

        public Action<int, int> OnLoadRoom { get; set; }

        public void BuildTower(S2C_ReqTower towerData)
        {
            _roomsData = towerData.TowerInfo.Floors;
            _mapUI.Init(_roomsData, OnRoomNodeClick);

            UpdateRoomTowerNodes(towerData.TowerInfo.CurrentFloor);
        }

        [SerializeField] int _lastFloor;
        public UnityEvent backEventWithProgress, backEventWithoutProgress;

        public void BackFromHere()
        {
            if (_lastFloor > 0)
                backEventWithProgress?.Invoke();
            else
                backEventWithoutProgress?.Invoke();
        }

        public void UpdateRoomTowerNodes(int currentFloor)
        {
            _lastFloor = currentFloor;
            _mapUI.UpdateNodeLockState(_roomsData, currentFloor);
        }

        private void OnRoomNodeClick(int floorIndex, int roomIndex)
        {
            OnLoadRoom?.Invoke(floorIndex, roomIndex);
            Debug.Log("Floor: " + floorIndex + ", Room: " + roomIndex + ", Type: " + _roomsData[floorIndex].RoomTypes[roomIndex]);
        }

        public void HideMap()
        {
            _mapUI.gameObject.SetActive(false);
        }

        public void ShowMap()
        {
            _mapUI.gameObject.SetActive(true);
        }
    }
}
