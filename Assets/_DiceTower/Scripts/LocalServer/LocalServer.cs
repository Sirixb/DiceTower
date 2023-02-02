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
        private CurrentTowerData _currentTowerData;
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
            _currentTowerData = new CurrentTowerData();
            _currentTowerData.TowerId = towerMap.id;
            _currentTowerData.TowerProgress = new TowerProgress[towerMap.floors.Count];
            for (int i = 0; i < _currentTowerData.TowerProgress.Length; i++)
            {
                _currentTowerData.TowerProgress[i] = new TowerProgress();
            }

            return (T)(object)towerMap;
        }

        public T Roulette<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];
            int layerIndex = (int)functionParameter["layerIndex"];
            RouletteResponse response = new RouletteResponse();

            // int index = Random.Range(0, _roomData.Treasure.prizes.Count);
            return (T)(object)response;
        }

        public T EnterRoom<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];
            EnterRoomResponse response = new EnterRoomResponse();
            return (T)(object)response;
        }

        public T CompleteRoom<T>(Dictionary<string, object> functionParameter)
        {
            int floor = (int)functionParameter["floor"];

            EnterRoomResponse response = new EnterRoomResponse();
            return (T)(object)response;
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