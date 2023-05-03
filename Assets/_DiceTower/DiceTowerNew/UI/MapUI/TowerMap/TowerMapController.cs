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
        private RoomBaseData[][] _roomsData;

        public void BuildTower(RoomBaseData[][] data)
        {
            _roomsData = data;
            _mapUI.Init(data, OnRoomNodeClick);
        }

        private void OnRoomNodeClick(int rowIndex, int roomIndex)
        {
            Debug.Log("Row: " + rowIndex + ", Room: " + roomIndex + ", Type: " + _roomsData[rowIndex][roomIndex].GetType().Name);
        }
        public void HideMap()
        {

        }

        public void ShowMap()
        {

        }
    }
}
