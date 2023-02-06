using System;
using System.Collections.Generic;
using UnityEngine;
using _DiceTower.Scripts;
using _DiceTower.Scripts.DataClasses;
using Timba.Patterns;
// using _DiceTower.Scripts.DataClasses;
using Unity.Plastic.Newtonsoft.Json;

namespace _DiceTower.Scripts.LocalServer
{
    public class LocalServer : MonoBehaviour
    {
        private CurrentTowerData _playerTower;
        private DataBaseManager _dataBaseManager;

        public void Awake()
        {
            _dataBaseManager = ServiceLocator.Instance.GetService<DataBaseManager>();
        }

        #region FUNCTIONS

        public T SelectTower<T>(Dictionary<string, object> functionParameter)
        {
            string towerName = (string)functionParameter["towerName"];
            TowerMap towerMap = _dataBaseManager.GetMainRoadTower(towerName);
            _playerTower = new CurrentTowerData();
            _playerTower.TowerId = towerMap.id;
            _playerTower.TowerProgress = new TowerProgress[towerMap.floors.Count];
            for (int i = 0; i < _playerTower.TowerProgress.Length; i++)
            {
                _playerTower.TowerProgress[i] = new TowerProgress();
            }

            return (T)(object)towerMap;
        }

        public T Roulette<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];
            int layerIndex = (int)functionParameter["layerIndex"];

            TreasureData treasure = _dataBaseManager.GetMainRoadTower(_playerTower.TowerId).floors[layerIndex]
                .RoomData[roomIndex].Treasure;
            int random = UnityEngine.Random.Range(0, treasure.prizes.Count);
            RouletteResponse rouletteResponse = new RouletteResponse
                { rouletteData = treasure, chosen = treasure.prizes[random] };
            return (T)(object)rouletteResponse;
        }

        public T EnterRoom<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];

            _playerTower.TowerProgress[_playerTower.CurrentFloor].SelectedRoom = roomIndex;


            EnterRoomResponse response = new EnterRoomResponse();
            response.roomData = _dataBaseManager.GetMainRoadTower(_playerTower.TowerId)
                .floors[_playerTower.CurrentFloor].RoomData[roomIndex];
            response.floor = _playerTower.CurrentFloor;
            response.roomIndex = roomIndex;
            return (T)(object)response;
        }

        public T CompleteRoom<T>(Dictionary<string, object> functionParameter)
        {
            int floor = (int)functionParameter["floor"];

            CompletedRoomResponse completedRoomResponse = new CompletedRoomResponse();
            if (_playerTower.CurrentFloor != floor)
            {
                completedRoomResponse.newFloor = _playerTower.CurrentFloor;
                return (T)(object)completedRoomResponse;
            }

            //RoomData completedRoom = _dataBaseManager.GetMainRoadTower(_playerTower.TowerId)
            //    .floors[_playerTower.CurrentFloor]
            //    .RoomData[_playerTower.TowerProgress[_playerTower.CurrentFloor].SelectedRoom];

            _playerTower.TowerProgress[_playerTower.CurrentFloor].IsCompleted = true;
            _playerTower.CurrentFloor++;

            completedRoomResponse.newFloor = _playerTower.CurrentFloor;
            //completedRoomResponse.roomData = completedRoom;

            return (T)(object)completedRoomResponse;
        }

        #endregion

        #region FUNCTIONS

        public string LoadTowers()
        {
            return JsonConvert.SerializeObject(_dataBaseManager.GetTowersData());
            return null;
        }

        #endregion

        public bool IsReady()
        {
            return true;
        }
    }
}