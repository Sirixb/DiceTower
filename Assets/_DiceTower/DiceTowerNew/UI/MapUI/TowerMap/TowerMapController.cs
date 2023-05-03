using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace DiceTowerNew
{
    public class TowerMapController : MonoBehaviour
    {
        [SerializeField] private TowerMapUI _mapUI;
        private RoomType[][] _roomsData;

        public Action<RoomType> OnLoadRoom { get; set; }

        public void BuildTower(S2C_ReqTower towerData)
        {
            _roomsData = towerData.RoomsPerRow;
            _mapUI.Init(_roomsData, OnRoomNodeClick);

            UpdateRoomTowerNodes(towerData.RoomsUnlocked);
        }

        public void UpdateRoomTowerNodes(List<(int, int)> runData)
        {
            _mapUI.UpdateNodeLockState(runData);
        }

        private void OnRoomNodeClick(int rowIndex, int roomIndex)
        {
            OnLoadRoom?.Invoke(_roomsData[rowIndex][roomIndex]);

            Debug.Log("Row: " + rowIndex + ", Room: " + roomIndex + ", Type: " + _roomsData[rowIndex][roomIndex].GetType().Name);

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
