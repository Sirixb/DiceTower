using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class TowerMapController : MonoBehaviour
    {
        [SerializeField] private TowerMapUI _mapUI;
        private TowerFloorData[] _roomsData;

        public Action<RoomType> OnLoadRoom { get; set; }

        public void BuildTower(S2C_ReqTower towerData)
        {
            _roomsData = towerData.Floors;
            _mapUI.Init(_roomsData, OnRoomNodeClick);

            UpdateRoomTowerNodes(towerData.CurrentFloor);
        }

        public void UpdateRoomTowerNodes(int currentFloor)
        {
            _mapUI.UpdateNodeLockState(_roomsData, currentFloor);
        }

        private void OnRoomNodeClick(int rowIndex, int roomIndex)
        {
            OnLoadRoom?.Invoke(_roomsData[rowIndex].RoomTypes[roomIndex]);

            Debug.Log("Floor: " + rowIndex + ", Room: " + roomIndex + ", Type: " + _roomsData[rowIndex].RoomTypes[roomIndex].GetType().Name);

            HideMap();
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
