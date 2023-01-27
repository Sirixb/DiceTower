using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class MapManager : MonoBehaviour
    {
        [SerializeField] private MapCreator _mapCreator;

        [SerializeField] private MapUI mapUI;

        private TowerMap _towerMap;
        public event Action<RoomData, int, int> OnLevelSelected;

        private int _currentTower;
        private int _currentFloor;
        private int _previousRoom;

        public void InitializeMap(TowerMap towerMap)
        {
            _towerMap = towerMap;
            mapUI.CreateMap(_towerMap, _currentFloor, _previousRoom);
            mapUI.OnLevelSelected += SelectLevel;
        }

        public RoomData GetRoomData(int layerIndex, int roomIndex)
        {
            return (RoomData)_towerMap.floors[layerIndex].RoomData[roomIndex].Clone();
        }

        public void NextLevel(int previousRoom)
        {
            _currentFloor++;
            _previousRoom = previousRoom;
            mapUI.CreateMap(_towerMap, _currentFloor, _previousRoom);
        }

        private void SelectLevel(int layer, int level)
        {
            OnLevelSelected?.Invoke((RoomData)_towerMap.floors[layer].RoomData[level].Clone(), layer, level);
        }
    }
}