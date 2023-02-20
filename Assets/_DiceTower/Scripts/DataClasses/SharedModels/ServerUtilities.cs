using System;
using System.Collections.Generic;
using System.Linq;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;
using static _DiceTower.Scripts.DataClasses.Response;

namespace _DiceTower.Scripts.DataClasses.SharedModels
{
    public static class ServerUtilities
    {
        /// <summary>
        /// Creates a TowerMap with randomly selected RoomData.
        /// </summary>
        /// <param name="towerMap">TowerMap to create.</param>
        /// <returns>A TowerMap with randomly selected RoomData.</returns>
        public static TowerMap CreateTower(TowerMap towerMap)
        {
            TowerMap playerTower = new TowerMap(towerMap.id);
            for (int i = 0; i < towerMap.floors.Count; i++)
            {
                if (towerMap.floors[i].amount < 1)
                {
                    towerMap.floors[i].amount = 1;
                }

                if (towerMap.floors[i].RoomData.Count <= 0)
                {
                    //Debug.LogError($"There is no rooms in floor {i} in tower {towerMap.id}");
                }

                playerTower.floors.Add(new TowerFloor());
                List<RoomData> rooms = new List<RoomData>(towerMap.floors[i].RoomData);
                for (int j = 0; j < towerMap.floors[i].amount; j++)
                {
                    RoomData roomData = GetRandomRoom(rooms);
                    playerTower.floors[i].RoomData.Add((RoomData)roomData.Clone());
                    rooms.Remove(roomData);
                    if (rooms.Count == 0)
                    {
                        rooms = new List<RoomData>(towerMap.floors[i].RoomData);
                    }
                }
            }

            CreateConnections(playerTower);
            return playerTower;
        }

        /// <summary>
        /// Enters a room and sets the MinigameData of the room.
        /// </summary>
        /// <param name="_playerTowerProgress">PlayerTowerProgress to use.</param>
        /// <param name="_minigameDatabase">MinigameDatabase to use.</param>
        /// <param name="roomIndex">Index of the room to enter.</param>
        /// <returns>An EnterRoomResponse.</returns>
        public static (EnterRoomResponse, PlayerTowerProgress) EnterRoomUtility(
            PlayerTowerProgress _playerTowerProgress, MinigameDatabase _minigameDatabase, int roomIndex)
        {
            var roomProgress = _playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor];
            var currentFloor = _playerTowerProgress.TowerMap.floors[_playerTowerProgress.CurrentFloor];

            // If the player was playing before, return a error and the last progress room saved
            if (!roomProgress.IsCompleted && roomProgress.SelectedRoom >= 0)
            {
                return (new EnterRoomResponse()
                {
                    roomData = currentFloor.RoomData[roomProgress.SelectedRoom],
                    floor = _playerTowerProgress.CurrentFloor,
                    roomIndex = roomProgress.SelectedRoom,
                    response = new Response()
                    {
                        responseState = ResponseState.Error,
                        message =
                            "<color=red>The player is trying to acceed into a incomplete played room by the wrong way. \n"
                            + $"Is necessary redirect into the last played RoomData. <b>Floor: {_playerTowerProgress.CurrentFloor}, Room: {roomProgress.SelectedRoom}</b> </color"
                    }
                }, _playerTowerProgress);
            }

            // If the player select a room that exceed the amount of rooms of the floor of the tower
            if (roomIndex >= currentFloor.RoomData.Count)
            {
                return (new EnterRoomResponse()
                {
                    response = new Response()
                    {
                        responseState = ResponseState.Error,
                        message =
                            $"<color=red>The room index tried to use {roomIndex} exceed the amount of the current floor.\nIs necessary go back to the main menu</color>"
                    }
                }, _playerTowerProgress);
            }

            //TODO VALIDATE THAT THE TOWER HAS THAT AMOUNT OF ROOMS
            roomProgress.SelectedRoom = roomIndex;
            var currentRoom = currentFloor.RoomData[roomIndex];

            // Subtrack the initial cost of the room
            _playerTowerProgress.PlayerData.gold -= currentRoom.betCost;

            // Set the minigame data according the roomType
            currentRoom.MinigameData = currentRoom.RoomType != RoomType.NPC
                ? GetRandomMinigameDataByRoom(currentRoom.RoomType)
                : GetRandomMinigameDataByNPC(currentRoom.RoomType);

            return (new EnterRoomResponse()
            {
                roomData = currentRoom,
                floor = _playerTowerProgress.CurrentFloor,
                roomIndex = roomIndex,
                isAbleToEnter = _playerTowerProgress.PlayerData.gold >= 0,
                response = new Response() { responseState = ResponseState.Success }
            }, _playerTowerProgress);

            #region Minigames Functions

            // Get a RoomData accoridng its type
            MinigameRoom GetMinigameRoom(RoomType _minigameRoomType)
                => _minigameDatabase.minigameRooms
                    ?.Where(x => x != null)
                    ?.FirstOrDefault(x => x.minigameRoomType == _minigameRoomType);

            // Get a Minigame according the RoomType and its MinigameType
            MinigameData GetMinigameData(RoomType _minigameRoomType, MinigameType _minigameType)
            {
                MinigameData minigameData = null;
                // Try to find a minigame of a specific room type
                if (_minigameDatabase.minigameRooms
                        ?.FirstOrDefault(x => x.minigameRoomType == _minigameRoomType)?.minigamesTypes
                        ?.Any(x => x == _minigameType) ?? false)
                {
                    // Get a minigame according the type
                    var searchedMinigameData = _minigameDatabase.minigameDatas
                        ?.Where(x => x != null)
                        ?.FirstOrDefault(x => x.minigameEnumName == _minigameType.ToString());

                    minigameData = searchedMinigameData;
                }

                return minigameData;
            }

            // Get a random minigame according its minigame room type
            MinigameData GetRandomMinigameDataByRoom(RoomType _minigameRoomType)
            {
                MinigameData minigameData = null;

                var minigameRoom = GetMinigameRoom(_minigameRoomType);
                if (minigameRoom != null)
                {
                    var minigames = minigameRoom.minigamesTypes.MixUp();
                    minigameData = GetMinigameData(_minigameRoomType, minigames[0]);
                }

                return minigameData;
            }

            // Get a random minigame according its NPC data. If the NPCData obtained still being null, get data according the room
            MinigameData GetRandomMinigameDataByNPC(RoomType _minigameRoomType)
            {
                MinigameData minigameData = null;

                // Check if npc have minigames attached. Else, use minigames of the room
                if (currentRoom is not null and { NpcData: not null and { npcMinigamesTypes: not null } })
                {
                    // Set a random value in queue to try for each Minigame linked in the NPC
                    var minigameTypesQueue = new Queue<MinigameType>(currentRoom.NpcData.npcMinigamesTypes.MixUp());

                    for (int i = 0; i < minigameTypesQueue.Count;)
                    {
                        var minigameType = minigameTypesQueue.Dequeue();
                        minigameData = GetMinigameData(_minigameRoomType, minigameType);

                        if (minigameData != null) break;
                    }

                    // Try to assign the searched NPCMinigame to Data; but, if its value is null, get a random minigame by the room
                    minigameData = minigameData ?? GetRandomMinigameDataByRoom(_minigameRoomType);
                }

                return minigameData;
            }

            #endregion Minigames Functions
        }

        /// <summary>
        /// Gets a random RoomData from a list of RoomData.
        /// </summary>
        /// <param name="rooms">List of RoomData.</param>
        /// <returns>A random RoomData from the list.</returns>
        /// TODO ADD SOME RULES IN ORDER TO HAVE SOME PRIORITIES LIKE GET A TREASURE FIRST IF THERE IS NO TREASURE IN THE TOWER YET
        private static RoomData GetRandomRoom(List<RoomData> rooms)
        {
            Random r = new Random();
            int index = r.Next(0, rooms.Count);
            return rooms[index];
        }

        /// <summary>
        /// Creates the connections between the RoomData of the TowerMap.
        /// </summary>
        /// <param name="towerMap">TowerMap to create connections.</param>
        private static void CreateConnections(TowerMap towerMap)
        {
            for (int i = 0; i < towerMap.floors.Count - 1; i++)
            {
                for (int j = 0; j < towerMap.floors[i].RoomData.Count; j++)
                {
                    float multiplier = (float)towerMap.floors[i + 1].RoomData.Count /
                                       towerMap.floors[i].RoomData.Count;
                    int connectionAmount = (int)Math.Ceiling((multiplier));
                    towerMap.floors[i].RoomData[j].connections = new List<int>();
                    //THIS CREATE ONLY SOME CONNECTIONS THAT NOT CROSS EACH OTHER
                    for (int k = 0; k < connectionAmount; k++)
                    {
                        towerMap.floors[i].RoomData[j].connections
                            .Add((int)Math.Floor(multiplier * j) + k);
                    }

                    // //THIS CREATE ALL CONNECTIONS
                    // for (int k = 0; k < layers[i + 1].RoomData.Count; k++)
                    // {
                    //     layers[i].RoomData[j].connections.Add(k);
                    // }
                }
            }
        }

        /// <summary>
        /// Handles the NPC interactions and rewards.
        /// </summary>
        /// <param name="npcChoice">Choice of the NPC.</param>
        /// <param name="playerTowerProgress">PlayerTowerProgress to use.</param>
        /// <returns>An NPCResponse.</returns>
        public static (NPCResponse, PlayerTowerProgress) NpcUtility(NPCDecision npcChoice,
            PlayerTowerProgress playerTowerProgress)
        {
            int roomIndex = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].SelectedRoom;
            RoomData roomData = playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor]
                .RoomData[roomIndex];
            Random random = new Random();
            var conversationModel =
                (NPCData.ConversationModel)roomData.NpcData.conversationsModels?.GetValue(random.Next(0,
                    roomData.NpcData.conversationsModels.Length));

            var npcResponse = new NPCResponse() { responseState = ResponseState.Success };
            switch (npcChoice)
            {
                case NPCDecision.Leave: break;

                case NPCDecision.HelpNPC:
                    // TODO: is necesary consider the inclution of set items besides set currency
                    if (conversationModel != null)
                        playerTowerProgress.PlayerData.gold +=
                            (npcResponse.coinsObtained = conversationModel.helpPlayerRewardModel.coinsToGet);
                    break;

                case NPCDecision.HurtNPC:
                    if (conversationModel != null)
                        playerTowerProgress.PlayerData.gold += (npcResponse.coinsObtained = random.Next(
                            conversationModel.hurtNPCRewardModel.minCoins,
                            conversationModel.hurtNPCRewardModel.maxCoins + 1));
                    break;

                case NPCDecision.ChallengeNPC:
                    break;

                default:
                    npcResponse.responseState = ResponseState.Error;
                    npcResponse.message =
                        $"<color>The {nameof(NPCDecision)} {npcChoice} is not included in any possible choises.</color>";
                    break;
            }

            return (npcResponse, playerTowerProgress);
        }

        /// <summary>
        /// Executes a turn in a combat between the player and a set of enemies
        /// </summary>
        /// <param name="playerTowerProgress">Player progress with current tower information</param>
        /// <param name="isBet">Whether the combat includes bet enemies or not</param>
        /// <param name="dicesDB">Database of available dices</param>
        /// <returns>Tuple with CombatResponse and updated PlayerTowerProgress</returns>
        /// <returns>Tuple containing a CombatResponse with the combat data and the updated PlayerTowerProgress</returns>
        public static (CombatResponse, PlayerTowerProgress) Combat(PlayerTowerProgress playerTowerProgress, bool isBet,
            DiceDB dicesDB)
        {
            CombatResponse combatResponse = new CombatResponse();

            int extraDices = 0;
            //int extraDices = _playerData.characterData.stats.speed / 10;
            List<DiceResponse> diceResponses = new List<DiceResponse>();

            int roomIndex = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].SelectedRoom;
            RoomData roomData = playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor]
                .RoomData[roomIndex];
            bool isBossRoom = roomData.RoomType == RoomType.Boss;
            if (isBossRoom && playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step == 0)
            {
                playerTowerProgress.PlayerData.health = playerTowerProgress.PlayerData.gold;
            }

            playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step++;

            List<EnemyData> enemies = roomData.CombatData.Enemies.ToList();
            if (isBet)
            {
                enemies.AddRange(playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor]
                    .RoomData[roomIndex].CombatData.BetEnemies);
            }

            enemies = enemies.Where(x => x.stats.isAlive).ToList();

            System.Random random = new System.Random();
            for (int i = 0; i < enemies.Count + extraDices; i++)
            {
                for (int j = 0;
                     i < enemies.Count &&
                     j < enemies[i].dices.Count || j < 1;
                     j++) //Make sure that there is at least 1 dice per enemy
                {
                    int faceIndex = random.Next(0, 6);
                    diceResponses.Add(new DiceResponse());
                    diceResponses[^1].faceResult = faceIndex;

                    //This code gets the specific dice values of the different type of dices
                    Dice dice = diceResponses.Count < playerTowerProgress.PlayerData.equippedDices.Count
                        ? dicesDB.dices.First(x => x.id == playerTowerProgress.PlayerData.equippedDices[i].ToString())
                        : dicesDB.dices.First(x => x.id == DiceEnum.Classic.ToString());

                    diceResponses[^1].diceResult = dice.values[faceIndex];
                }
            }


            int m = 0;
            for (int i = 0; i < enemies.Count; i++)
            {
                int diceAmount = enemies[i].dices.Count;
                if (diceAmount <= 0)
                {
                    diceAmount = 1;
                }

                for (int k = 0; k < diceAmount; k++)
                {
                    //CRITICS
                    // diceResponses[m].isCritic =
                    //     playerTowerProgress.PlayerData.characterData.stats.luck > random.Next(0, 100);
                    diceResponses[m].isCritic =
                        0 > random.Next(0, 100);
                    //IN THIS MOMENT 0 MEANS 0% CHANCE OF CRITIC
                    int result = diceResponses[m].isCritic
                        ? diceResponses[m].diceResult * 2
                        : diceResponses[m].diceResult;
                    int difference = result - enemies[i].diceResults[k];

                    if (isBossRoom)
                    {
                        if (difference < 0)
                        {
                            playerTowerProgress.PlayerData.health += difference;
                        }
                    }
                    else
                    {
                        playerTowerProgress.PlayerData.gold += difference;
                    }


                    if (difference >= 0)
                    {
                        enemies[i].stats.health -= 1 + difference;
                        if (enemies[i].stats.health <= 0)
                        {
                            enemies[i].stats.isAlive = false;
                        }
                    }

                    m++;
                    if (isBossRoom)
                    {
                        if (playerTowerProgress.PlayerData.health <= 0)
                        {
                            playerTowerProgress.PlayerData.health = 0;
                            combatResponse.isVictory = false;
                            break;
                        }
                    }
                    else
                    {
                        if (playerTowerProgress.PlayerData.gold <= 0)
                        {
                            playerTowerProgress.PlayerData.gold = 0;
                            combatResponse.isVictory = false;
                            break;
                        }
                    }
                }
            }

            combatResponse.diceResults = diceResponses.ToArray();

            if (roomData.RoomType == RoomType.Boss && playerTowerProgress.PlayerData.health > 0 &&
                AreAllEnemiesKilled(enemies))
            {
                combatResponse.isVictory = true;
            }

            if (roomData.RoomType == RoomType.Combat && playerTowerProgress.PlayerData.gold > 0)
            {
                combatResponse.isVictory = true;
            }

            combatResponse.playerData = playerTowerProgress.PlayerData;
            combatResponse.roomData = roomData;

            return (combatResponse, playerTowerProgress);


            bool AreAllEnemiesKilled(List<EnemyData> enemyData)
            {
                return enemyData.FirstOrDefault(x => x.stats.isAlive) == null;
            }
        }

        /// <summary>
        /// Handles the trap utility.
        /// </summary>
        /// <param name="tile">The tile of the trap.</param>
        /// <param name="step">The step of the trap.</param>
        /// <param name="playerTowerProgress">The <see cref="PlayerTowerProgress"/> object.</param>
        /// <returns>A <see cref="TrapResponse"/> object with the trap result and the <see cref="PlayerTowerProgress"/> object updated.</returns>
        public static PlayerTowerProgress CreatePlayerProgress(TowerMap towerMap)
        {
            PlayerTowerProgress playerTowerProgress = new PlayerTowerProgress();
            playerTowerProgress.TowerId = towerMap.id;
            playerTowerProgress.TowerProgress = new TowerProgress[towerMap.floors.Count];
            playerTowerProgress.TowerMap = CreateTower(towerMap);
            playerTowerProgress.PlayerData = new PlayerData();
            playerTowerProgress.PlayerData.gold = 10;
            for (int i = 0; i < playerTowerProgress.TowerProgress.Length; i++)
            {
                playerTowerProgress.TowerProgress[i] = new TowerProgress();
            }

            return playerTowerProgress;
        }

        

       

        #region Minigame Utilities

        /// <summary>
        /// Handles the Rock-Paper-Scissor request.
        /// </summary>
        /// <param name="_playerSelection">The selection of the player.</param>
        /// <param name="_playerTowerProgress">The <see cref="PlayerTowerProgress"/> object.</param>
        /// <returns>A <see cref="RPSResponse"/> object with the request result, the minigame result and the rewards if exists.</returns>
        public static (RPSResponse _rpsResponse, PlayerTowerProgress _playerTowerProgress) RPSRequest(
            RockPaperScissorType _playerSelection, PlayerTowerProgress _playerTowerProgress)
        {
            var roomProgress = _playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor];
            var currentRoom = _playerTowerProgress.TowerMap.floors[_playerTowerProgress.CurrentFloor]
                .RoomData[roomProgress.SelectedRoom];
            var rpcTypes = (RockPaperScissorType[])Enum.GetValues(typeof(RockPaperScissorType));

            var random = new Random();
            var randomType = rpcTypes[random.Next(0, rpcTypes.Length)];
            var minigameResult = DetermineWinner();

            // Register into the progress the minigame result to use it in analitics in a future
            roomProgress.MinigameResultData = new MinigameResultData()
            {
                MinigameType = MinigameType.RockPaperScissor,
                MinigameResult = minigameResult
            };

            // If the player won, set the stats into playerTowerProgress
            if (minigameResult == MinigameResult.Win)
                SetMinigameRewards(_playerTowerProgress, currentRoom.MinigameRewardModels);

            // Return the RPS response with the request result, the minigame result and the rewards if exists
            return (new RPSResponse()
            {
                responseState = ResponseState.Success,
                MinigameResult = minigameResult,
                NPCResultType = randomType,
                MinigameRewardModels = currentRoom.MinigameRewardModels?.Select(x => (MinigameRewardModel)x.Clone())?.ToArray()
            }, _playerTowerProgress);

            #region RPSRequest - Internal

            // Determine the winner of the RPS according the value of the NPC and the value of the Player
            MinigameResult DetermineWinner() =>
                _playerSelection == randomType
                    ?
                    // If the value is equal than npc, tie.
                    MinigameResult.Tie
                    : (_playerSelection, randomType) switch
                    {
                        // If the value of the player and enemy is one of these, win. 
                        (RockPaperScissorType.rock, RockPaperScissorType.scissor) or
                            (RockPaperScissorType.scissor, RockPaperScissorType.paper) or
                            (RockPaperScissorType.paper, RockPaperScissorType.rock)
                            => MinigameResult.Win,

                        // If the values is not determined up, lose.
                        _ => MinigameResult.Lose,
                    };

            #endregion RPSRequest - Internal
        }

        

        /// <summary> Handles the trap utility </summary>
        /// <param name="tile">The tile of the trap.</param>
        /// <param name="step">The step of the trap.</param>
        /// <param name="playerTowerProgress">The <see cref="PlayerTowerProgress"/> object.</param>
        /// <returns>A <see cref="TrapResponse"/> object with the trap result and the <see cref="PlayerTowerProgress"/> object updated.</returns>
        public static (TrapResponse trapResponse, PlayerTowerProgress _playerTowerProgress) TrapUtility(int tile, int step, PlayerTowerProgress playerTowerProgress) {
            int roomIndex = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].SelectedRoom;
            RoomData roomData = playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor]
                .RoomData[roomIndex];

            TrapResponse trapResponse = new TrapResponse();

            if (roomData.TrapData.TrapMatrix is null or { Length: 0 })
                roomData.TrapData.TrapMatrix = CreateTrap(3);

            if (step != playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step) {
                trapResponse.responseState = ResponseState.Error;
                trapResponse.step = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step;
                trapResponse.message =
                    $"The step number is different to player step, update player step to this{playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step}";
                return (trapResponse, playerTowerProgress);
            }

            if (step >= roomData.TrapData.TrapMatrix.Length) {
                trapResponse.responseState = ResponseState.Error;
                trapResponse.step = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step;
                trapResponse.message = $"This trap is already completed";
                return (trapResponse, playerTowerProgress);
            }

            var rewardsModels = roomData.MinigameRewardModels?.Select(x => (MinigameRewardModel)x.Clone())?.ToArray(); 
            switch (roomData.TrapData
                        .TrapMatrix[playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step]
                        .Traps[tile]) {
                case TrapOptions.Reward:
                    trapResponse.MinigameResult = MinigameResult.Win;
                    break;

                case TrapOptions.Trap:
                    Array.ForEach(rewardsModels, x => x.Quantity *= -1);
                    trapResponse.MinigameResult = MinigameResult.Lose;
                    break;

                default:
                    rewardsModels = null;
                    trapResponse.MinigameResult = MinigameResult.Indeterminated;
                    break;
            }

            var towerProgress = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor];
            trapResponse.Floor = roomData.TrapData.TrapMatrix[towerProgress.step];
            towerProgress.step++;

            trapResponse.coinsObtained = rewardsModels?.Where(x => x.RewardType == RewardType.Currency)?.Sum(x => x.Quantity) ?? 0;
            trapResponse.currentCoins = playerTowerProgress.PlayerData.gold;
            trapResponse.step = towerProgress.step;
            trapResponse.MinigameRewardModels = roomData.MinigameRewardModels?.Select(x => (MinigameRewardModel)x.Clone())?.ToArray();

            return (trapResponse, playerTowerProgress);

            #region TrapUtility - Internal
            // Creates a new TrapFloor array with the specified size and random TrapOption
            TrapFloor[] CreateTrap(int size) {
                TrapFloor[] trapMatrix = new TrapFloor[size];

                for (int i = 0; i < trapMatrix.Length; i++) {
                    trapMatrix[i] = new TrapFloor();
                    trapMatrix[i].Traps = new TrapOptions[size];
                    Random random = new Random();
                    int trapOptionAmount = Enum.GetNames(typeof(TrapOptions)).Length;
                    int initValue = random.Next(0, trapOptionAmount);

                    for (int j = 0; j < trapMatrix[i].Traps.Length; j++) 
                        trapMatrix[i].Traps[j] = (TrapOptions)((initValue + j) % trapOptionAmount);
                }

                return trapMatrix;
            }
            #endregion TrapUtility - Internal
        }

        /// <summary> Set player values according the rewards got in the minigame </summary>
        /// <param name="_playerTowerProgres">Player's
        private static void SetMinigameRewards(PlayerTowerProgress _playerTowerProgres,
            MinigameRewardModel[] _minigameRewards) {
            if (_minigameRewards != null)
                foreach (var rewardModel in _minigameRewards) {
                    switch (rewardModel.RewardType) {
                        case RewardType.Currency:
                            _playerTowerProgres.PlayerData.gold += rewardModel.Quantity;
                            break;

                        case RewardType.Item:
                            // TODO: set items and their quantity
                            break;

                        default: break;
                    }
                }
        }
        #endregion
    }
}