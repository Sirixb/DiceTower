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
        /// <summary>
        /// Selects a tower from the database and creates a <see cref="PlayerTowerProgress"/>
        /// </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="PlayerTowerProgress"/> object</returns>
        public T SelectTower<T>(Dictionary<string, object> functionParameter)
        {
            string towerName = (string)functionParameter["towerName"];
            string towerMapJson=JsonConvert.SerializeObject(_dataBaseManager.GetMainRoadTower(towerName));
            TowerMap towerMap = JsonConvert.DeserializeObject<TowerMap>(towerMapJson);
            _playerTowerProgress = ServerUtilities.CreatePlayerProgress(towerMap);


            return (T)(object)_playerTowerProgress;
        }

        /// <summary>
        /// Plays the roulette minigame
        /// </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="RouletteResponse"/> object</returns>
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
        /// <summary>
        /// Enters a room and creates a <see cref="EnterRoomResponse"/>
        /// </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="EnterRoomResponse"/> object</returns>
        public T EnterRoom<T>(Dictionary<string, object> functionParameter)
        {
            int roomIndex = (int)functionParameter["roomIndex"];

            EnterRoomResponse enterRoomResponse = null;
            (enterRoomResponse, _playerTowerProgress) = ServerUtilities.EnterRoomUtility(
                _playerTowerProgress, 
                _dataBaseManager.MinigameDatabase, roomIndex);

            return (T)(object)enterRoomResponse;
        }
        /// <summary>
        /// Completes a room and creates a <see cref="CompletedRoomResponse"/>
        /// TODO THIS FUNCTION SHOULD NOT EXIST, EACH ROOM HAVE TO KNOW WHEN THE GAME ENDS AND COMPLETE THE ROOM ITSELF
        /// </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="CompletedRoomResponse"/> object</returns>
        public T CompleteRoom<T>(Dictionary<string, object> functionParameter)
        {
            int floor = (int)functionParameter["floor"];

            CompletedRoomResponse completedRoomResponse = new CompletedRoomResponse();
            if (_playerTowerProgress.CurrentFloor != floor)
            {
                completedRoomResponse.newFloor = _playerTowerProgress.CurrentFloor;
                return (T)(object)completedRoomResponse;
            }

            

            _playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor].IsCompleted = true;
            _playerTowerProgress.CurrentFloor++;

            completedRoomResponse.newFloor = _playerTowerProgress.CurrentFloor;

            return (T)(object)completedRoomResponse;
        }
        /// <summary>
        /// Makes a request to an NPC and creates a <see cref="NPCResponse"/>
        /// </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="NPCResponse"/> object</returns>
        public T NpcRequest<T>(Dictionary<string, object> functionParameter)
        {
            var npcChoice = (NPCDecision)functionParameter["NPCDecision"];

            NPCResponse npcResponse;
            (npcResponse, _playerTowerProgress) = ServerUtilities.NpcUtility(npcChoice, _playerTowerProgress);

            return (T)(object)npcResponse;
        }

        /// <summary> Makes a request to Rock Paper Scissors minigame and creates a <see cref="RPSResponse"/> </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="RPSResponse"/> object</returns>
        public T RPSRequest<T>(Dictionary<string, object> functionParameter) {
            var playerSelection = (RockPaperScissorType)functionParameter["playerSelection"];

            RPSResponse rpsResponse;
            (rpsResponse, _playerTowerProgress) =
                ServerUtilities.RPSRequest(playerSelection, _playerTowerProgress);

            return (T)(object)rpsResponse;
        }

        /// <summary> Makes a request to a trap and creates a <see cref="TrapResponse"/> </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="TrapResponse"/> object</returns>
        public T TilesAnsTrapsRequest<T>(Dictionary<string, object> functionParameter)
        {
            int playerTile = (int)functionParameter["playerTile"];
            TrapResponse trapResponse;
            (trapResponse, _playerTowerProgress) =
                ServerUtilities.TilesAnsTrapsUtility(playerTile, _playerTowerProgress);

            return (T)(object)trapResponse;
        }

        /// <summary> Makes a request to The Straw Warriors utility and creates a <see cref="TSWResponse"/> </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="TSWResponse"/> object</returns>
        public T TSWRequest<T>(Dictionary<string, object> functionParameter)
        {
            var warriorsCountKey = "warriorsCount";
            var warriorIndexKey = "warriorIndex";

            byte? warriorsCount = null;
            byte? warriorIndex = null;
            if (functionParameter != null) { 
                warriorsCount = functionParameter.ContainsKey(warriorsCountKey) ? (byte?)functionParameter[warriorsCountKey] : null;
                warriorIndex = functionParameter.ContainsKey(warriorIndexKey) ? (byte?)functionParameter[warriorIndexKey] : null;
            }

            TSWResponse tswResponse;
            (tswResponse, _playerTowerProgress) =
                ServerUtilities.TSWUtility(warriorsCount, warriorIndex, _playerTowerProgress);

            return (T)(object)tswResponse;
        }

        #endregion

        #region FUNCTIONS
        /// <summary>
        /// Loads all the towers from the database and serializes them
        /// </summary>
        /// <returns>A JSON string with the towers</returns>
        public string LoadTowers()
        {
            return JsonConvert.SerializeObject(_dataBaseManager.GetTowersData());
        }
        /// <summary>
        /// Loads all the dices from the database and serializes them
        /// </summary>
        /// <returns>A JSON string with the dices</returns>
        public string LoadDiceDB()
        {
            return JsonConvert.SerializeObject(_dataBaseManager.GetAllDices());
        }
        
        /// <summary>
        /// Loads the minigame DB and serializes it
        /// </summary>
        /// <returns>A JSON string with the minigames</returns>
        public string LoadMinigameDB() => JsonConvert.SerializeObject(_dataBaseManager.MinigameDatabase);

        #endregion
        /// <summary>
        /// Checks if the server is ready
        /// </summary>
        /// <returns>true if the server is ready</returns>
        public bool IsReady()
        {
            return true;
        }
        /// <summary>
        /// Plays the combat minigame
        /// </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="functionParameter">Dictionary containing the parameters</param>
        /// <returns>A <see cref="CombatResponse"/> object</returns>
        public T Combat<T>(Dictionary<string, object> functionParameter)
        {
            bool isBet = (bool)functionParameter["isBet"];

            CombatResponse combatResponse = new CombatResponse();

            (combatResponse, _playerTowerProgress) =
                ServerUtilities.Combat(_playerTowerProgress, isBet, _dataBaseManager.GetAllDices());


            return (T)(object)combatResponse;
        }

        
        public T GetDices<T>(Dictionary<string, object> functionParameter)
        {
            int amountOfDices = (int)functionParameter["amountOfDices"];
            //public List<DiceResponse> GetDices(int amountOfDices)
            RollDicesResponse dicesResponse = new RollDicesResponse();

            (dicesResponse, _playerTowerProgress) = 
                ServerUtilities.RollDices(_playerTowerProgress, amountOfDices, _dataBaseManager.GetAllDices());
            
            return (T)(object)dicesResponse;
        }
    }
}