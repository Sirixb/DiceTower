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
        public event Action<RoomData> OnLevelSelected;

        private int _currentTower;
        private int _currentRoom;

        public void InitializeMap()
        {
            mapUI.CreateMap(towerMaps[0], _currentRoom);
            mapUI.OnLevelSelected += SelectLevel;
        }

        public RoomData GetRoomData(int towerIndex, int roomIndex)
        {
            return towerMaps[towerIndex].rooms[roomIndex];
        }

        public void NextLevel()
        {
            _currentRoom++;
            mapUI.CreateMap(towerMaps[0], _currentRoom);
        }
        private void SelectLevel(int level)
        {
            OnLevelSelected?.Invoke(towerMaps[0].rooms[level]);
        }
    }
}