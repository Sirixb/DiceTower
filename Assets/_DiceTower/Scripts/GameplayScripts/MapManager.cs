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

        //TODO 
        [SerializeField] private List<TowerMap> towerMaps;
        public event Action<RoomData, int, int> OnLevelSelected;

        private int _currentTower;
        private int _currentFloor;
        private int _previousRoom;

        public void InitializeMap(int selectedTower)
        {
            mapUI.CreateMap(towerMaps[selectedTower], _currentFloor, _previousRoom);
            mapUI.OnLevelSelected += SelectLevel;
        }

        public RoomData GetRoomData(int towerIndex, int layerIndex, int roomIndex)
        {
            return (RoomData)towerMaps[towerIndex].layers[layerIndex].RoomData[roomIndex].Clone();
        }

        public void NextLevel(int previousRoom)
        {
            _currentFloor++;
            _previousRoom = previousRoom;
            mapUI.CreateMap(towerMaps[0], _currentFloor, _previousRoom);
        }

        private void SelectLevel(int layer, int level)
        {
            OnLevelSelected?.Invoke((RoomData)towerMaps[0].layers[layer].RoomData[level].Clone(), layer, level);
        }
    }
}