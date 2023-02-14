using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using _DiceTower.Scripts;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using Sirenix.Utilities;
using Timba.Patterns;
// using _DiceTower.Scripts.DataClasses;
using Unity.Plastic.Newtonsoft.Json;
using Random = UnityEngine.Random;
using static _DiceTower.Scripts.DataClasses.NPCData;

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
            string towerMapJson=JsonConvert.SerializeObject(_dataBaseManager.GetMainRoadTower(towerName));
            TowerMap towerMap = JsonConvert.DeserializeObject<TowerMap>(towerMapJson);
            _playerTowerProgress = ServerUtilities.CreatePlayerProgress(towerMap);


            return (T)(object)_playerTowerProgress;
        }


        public T Roulette<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];
            int layerIndex = (int)functionParameter["layerIndex"];

            // TreasureData treasure = _dataBaseManager.GetMainRoadTower(_playerTowerProgress.TowerId).floors[layerIndex]
            //     .RoomData[roomIndex].Treasure;
            TreasureData treasure = _playerTowerProgress.TowerMap.floors[layerIndex]
                .RoomData[roomIndex].Treasure;
            int random = Random.Range(0, treasure.prizes.Count);
            RouletteResponse rouletteResponse = new RouletteResponse
                { rouletteData = treasure, chosen = treasure.prizes[random] };
            _playerTowerProgress.PlayerData.gold += treasure.prizes[random].amount;
            return (T)(object)rouletteResponse;
        }

        public T EnterRoom<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];

            EnterRoomResponse enterRoomResponse = null;
            (enterRoomResponse, _playerTowerProgress) = ServerUtilities.EnterRoomUtility(
                _playerTowerProgress, 
                _dataBaseManager.MinigameDatabase, roomIndex);

            return (T)(object)enterRoomResponse;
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

        public T NpcRequest<T>(Dictionary<string, object> functionParameter)
        {
            var npcChoice = (NPCDecision)functionParameter["NPCDecision"];

            NPCResponse npcResponse;
            (npcResponse, _playerTowerProgress) = ServerUtilities.NpcUtility(npcChoice, _playerTowerProgress);

            return (T)(object)npcResponse;
        }

        public T TrapRequest<T>(Dictionary<string, object> functionParameter)
        {
            int playerTile = (int)functionParameter["playerTile"];
            int stepNumber = (int)functionParameter["stepNumber"];
            TrapResponse trapResponse;
            (trapResponse, _playerTowerProgress) =
                ServerUtilities.TrapUtility(playerTile, stepNumber, _playerTowerProgress);

            return (T)(object)trapResponse;
        }

        public T RPSRequest<T>(Dictionary<string, object> functionParameter) { 
            var playerSelection = (RockPaperScissorType)functionParameter["playerSelection"];

            RPSResponse rpsResponse;
            (rpsResponse, _playerTowerProgress) =
                ServerUtilities.RPSRequest(playerSelection, _playerTowerProgress);

            return (T)(object)rpsResponse;
        }

        #endregion

        #region FUNCTIONS

        public string LoadTowers()
        {
            return JsonConvert.SerializeObject(_dataBaseManager.GetTowersData());
        }

        public string LoadDiceDB()
        {
            return JsonConvert.SerializeObject(_dataBaseManager.GetAllDices());
        }
        
        /// <summary> Load locally the minigameDB and serialize it </summary>
        public string LoadMinigameDB() => JsonConvert.SerializeObject(_dataBaseManager.MinigameDatabase);

        #endregion

        public bool IsReady()
        {
            return true;
        }

        public T Combat<T>(Dictionary<string, object> functionParameter)
        {
            bool isBet = (bool)functionParameter["isBet"];

            CombatResponse combatResponse = new CombatResponse();

            (combatResponse, _playerTowerProgress) =
                ServerUtilities.Combat(_playerTowerProgress, isBet, _dataBaseManager.GetAllDices());


            return (T)(object)combatResponse;
        }
    }
}