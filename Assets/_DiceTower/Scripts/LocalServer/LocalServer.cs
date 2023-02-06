using System;
using System.Collections.Generic;
using UnityEngine;
using _DiceTower.Scripts;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using Timba.Patterns;
// using _DiceTower.Scripts.DataClasses;
using Unity.Plastic.Newtonsoft.Json;
using Random = System.Random;

namespace _DiceTower.Scripts.LocalServer
{
    public class LocalServer : MonoBehaviour
    {
        //INTERNAL DATA
        private PlayerTowerProgress _playerTowerProgress;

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
            _playerTowerProgress = new PlayerTowerProgress();
            _playerTowerProgress.CurrencyAmount = 10;
            _playerTowerProgress.TowerId = towerMap.id;
            _playerTowerProgress.TowerProgress = new TowerProgress[towerMap.floors.Count];
            _playerTowerProgress.TowerMap = ServerUtilities.CreateTower(towerMap);
            for (int i = 0; i < _playerTowerProgress.TowerProgress.Length; i++)
            {
                _playerTowerProgress.TowerProgress[i] = new TowerProgress();
            }

            return (T)(object)_playerTowerProgress.TowerMap;
        }

       

        public T Roulette<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];
            int layerIndex = (int)functionParameter["layerIndex"];

            // TreasureData treasure = _dataBaseManager.GetMainRoadTower(_playerTowerProgress.TowerId).floors[layerIndex]
            //     .RoomData[roomIndex].Treasure;
            TreasureData treasure = _playerTowerProgress.TowerMap.floors[layerIndex]
                .RoomData[roomIndex].Treasure;
            int random = UnityEngine.Random.Range(0, treasure.prizes.Count);
            RouletteResponse rouletteResponse = new RouletteResponse
                { rouletteData = treasure, chosen = treasure.prizes[random] };
            _playerTowerProgress.CurrencyAmount += treasure.prizes[random].amount;
            return (T)(object)rouletteResponse;
        }

        public T EnterRoom<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];

            _playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor].SelectedRoom = roomIndex;


            EnterRoomResponse response = new EnterRoomResponse();
            response.roomData = _playerTowerProgress.TowerMap.floors[_playerTowerProgress.CurrentFloor]
                .RoomData[roomIndex];
            // response.roomData = _dataBaseManager.GetMainRoadTower(_playerTowerProgress.TowerId)
            //     .floors[_playerTowerProgress.CurrentFloor].RoomData[roomIndex];
            response.floor = _playerTowerProgress.CurrentFloor;
            response.roomIndex = roomIndex;
            return (T)(object)response;
        }

        public T CompleteRoom<T>(Dictionary<string, object> functionParameter)
        {
            int floor = (int)functionParameter["floor"];

            CompletedRoomResponse completedRoomResponse = new CompletedRoomResponse();
            if (_playerTowerProgress.CurrentFloor != floor)
            {
                completedRoomResponse.newFloor = _playerTowerProgress.CurrentFloor;
                return (T)(object)completedRoomResponse;
            }

            //RoomData completedRoom = _dataBaseManager.GetMainRoadTower(_playerTowerProgress.TowerId)
            //    .floors[_playerTowerProgress.CurrentFloor]
            //    .RoomData[_playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor].SelectedRoom];

            _playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor].IsCompleted = true;
            _playerTowerProgress.CurrentFloor++;

            completedRoomResponse.newFloor = _playerTowerProgress.CurrentFloor;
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