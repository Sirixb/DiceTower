using System;
using System.Collections.Generic;
using System.Linq;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData.TheStrawWarriorsModel;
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
            //TODO REMOVE THIS SO THERE IS PROGRESS IN THE TOWERS
            // roomProgress.SelectedRoom = roomIndex;
            roomProgress.SelectedRoom = -1;
            var currentRoom = currentFloor.RoomData[roomIndex];

            // Subtrack the initial cost of the room
            _playerTowerProgress.PlayerData.gold -= currentRoom.betCost;

            // Set the minigame data according the roomType
            currentRoom.MinigameData = currentRoom.RoomType != RoomType.NPC
                ? GetRandomMinigameDataByRoom(currentRoom.RoomType)
                : GetRandomMinigameDataByNPC(currentRoom.RoomType);

            Random rand = new Random();
            List<EnemyData> enemies = new List<EnemyData>();
            int amountOfEnemies = rand.Next(currentRoom.CombatData.minEnemyAmount, currentRoom.CombatData.Enemies.Length + 1);

            for (int i = 0; i < amountOfEnemies; i++)
            {
                enemies.Add(currentRoom.CombatData.Enemies[i]);
            }

            currentRoom.CombatData.CurrentEnemies = enemies.ToArray();
            
            foreach (EnemyData enemy in currentRoom.CombatData.Enemies)
            {
                enemy.diceResults.Clear();
                enemy.diceResults.Add(rand.Next(enemy.minDiceValue, enemy.maxDiceValue + 1));
            }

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
            MinigameData GetRandomMinigameDataByNPC(RoomType _minigameRoomType) {
                MinigameData minigameData = null;

                // Check if npc have minigames attached. Else, use minigames of the room
                if (currentRoom is not null and { NpcData: not null and { npcMinigamesTypes: not null } }) {
                    // Set a random value in queue to try for each Minigame linked in the NPC
                    var minigameTypesQueue = new Queue<MinigameType>(currentRoom.NpcData.npcMinigamesTypes.MixUp());

                    for (int i = 0; i < minigameTypesQueue.Count;) {
                        var minigameType = minigameTypesQueue.Dequeue();
                        minigameData = GetMinigameData(_minigameRoomType, minigameType);

                        if (minigameData != null) break;
                    }

                    // Try to assign the searched NPCMinigame to Data; but, if its value is null, get a random minigame by the room
                    minigameData = minigameData ?? GetRandomMinigameDataByRoom(_minigameRoomType);
                } 
                
                // If the NPCTypes aren't defined, use any minigame asociated to the room
                else minigameData = GetRandomMinigameDataByRoom(currentRoom.RoomType);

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

        public static (RollDicesResponse, PlayerTowerProgress) RollDices(PlayerTowerProgress playerTowerProgress, int amountOfDices, DiceDB dicesDB)
        {
            var diceResponse = new RollDicesResponse();

            var diceResponses = new List<DiceResponse>();
            Random random = new Random();
            for (int i = 0; i < amountOfDices; i++)
            {
                int faceIndex = random.Next(0, 6);
                diceResponses.Add(new DiceResponse());
                diceResponses[^1].faceResult = faceIndex;

                //This code gets the specific dice values of the different type of dices
                Dice dice = diceResponses.Count < playerTowerProgress.PlayerData.equippedDices.Count
                    ? dicesDB.dices.First(x => x.id == playerTowerProgress.PlayerData.equippedDices[i].ToString())
                    : dicesDB.dices.First(x => x.id == DiceEnum.Classic.ToString());

                diceResponses[^1].diceResult = dice.values[faceIndex];
                
                diceResponses[^1].isCritic = 0 > random.Next(0, 100);
            }

            diceResponse.dices = diceResponses;
            
            return  (diceResponse, playerTowerProgress);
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
            var combatResponse = new CombatResponse();
            var stepKey = "Step";
            var extraDices = 0;

            //int extraDices = _playerData.characterData.stats.speed / 10;
            var diceResponses = new List<DiceResponse>();

            var roomProgress = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor];
            var roomIndex = roomProgress.SelectedRoom;
            var roomData = playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor].RoomData[roomIndex];
            var isBossRoom = roomData.RoomType == RoomType.Boss;

            // If the register data has not the key of the current progress, register it
            if (roomProgress.roomRegisterData == null) 
                roomProgress.roomRegisterData = new() { [stepKey] = 0};

            var currentStep = (int)roomProgress.roomRegisterData[stepKey];

            // Set the health according the gold only if combat is beginning or is the boss combat
            if (isBossRoom && currentStep == 0)
                playerTowerProgress.PlayerData.health = playerTowerProgress.PlayerData.gold;

            roomProgress.roomRegisterData[stepKey] = (int)roomProgress.roomRegisterData[stepKey] + 1;

            List<EnemyData> enemies = roomData.CombatData.Enemies.ToList();
            if (isBet)
            {
                enemies.AddRange(playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor]
                    .RoomData[roomIndex].CombatData.CurrentEnemies);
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

        /// <summary> Handles the Rock-Paper-Scissor request. </summary>
        /// <param name="_playerSelection">The selection of the player.</param>
        /// <param name="_playerTowerProgress">The <see cref="PlayerTowerProgress"/> object.</param>
        /// <returns>A <see cref="RPSResponse"/> object with the request result, the minigame result and the rewards if exists.</returns>
        public static (RPSResponse _rpsResponse, PlayerTowerProgress _playerTowerProgress) RPSRequest(
            RockPaperScissorType _playerSelection, PlayerTowerProgress _playerTowerProgress)
        {
            var roomProgress = _playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor];
            var currentRoom = _playerTowerProgress.TowerMap.floors[_playerTowerProgress.CurrentFloor].RoomData[roomProgress.SelectedRoom];
            var rpcTypes = (RockPaperScissorType[])Enum.GetValues(typeof(RockPaperScissorType));

            var random = new Random();
            var randomType = rpcTypes[random.Next(0, rpcTypes.Length)];
            var minigameResult = DetermineWinner();

            // Register into the progress the minigame result to use it in analitics in a future
            roomProgress.MinigameResultData = new MinigameResultData() {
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
        /// <param name="playerTowerProgress">The <see cref="PlayerTowerProgress"/> object.</param>
        /// <returns>A <see cref="TrapResponse"/> object with the trap result and the <see cref="PlayerTowerProgress"/> object updated.</returns>
        public static (TrapResponse trapResponse, PlayerTowerProgress _playerTowerProgress) TilesAnsTrapsUtility(
            int tile, PlayerTowerProgress playerTowerProgress) 
        {
            var trapResponse = new TrapResponse();
            var stepKey = "Step";

            var roomProgress = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor];
            var roomIndex = roomProgress.SelectedRoom;
            var roomData = playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor].RoomData[roomIndex];

            // Check if the matrix was setted into the TowerDatabase roomData. If so, use it. If not, create it
            if (roomData.TrapData.TrapMatrix is null or { Length: 0 })
                roomData.TrapData.TrapMatrix = CreateTrap(roomData.MinigameData.tileAndTrapsModel.matrixLenght);

            // If the register data has not the key of the current progress, register it since the start line (-1 value)
            if (roomProgress.roomRegisterData == null) 
                roomProgress.roomRegisterData = new() { [stepKey] = 0 };

            var currentStep = (int)roomProgress.roomRegisterData[stepKey];

            // If the steps is over -1 (one grid selected) show rewards
            if (currentStep >= 0) { 
                var rewardsModels = roomData.MinigameRewardModels?.Select(x => (MinigameRewardModel)x.Clone())?.ToArray(); 
                switch (roomData.TrapData.TrapMatrix[currentStep].Traps[tile]) {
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

                SetMinigameRewards(playerTowerProgress, rewardsModels);

                var towerProgress = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor];
                trapResponse.Floor = roomData.TrapData.TrapMatrix[currentStep];

                trapResponse.coinsObtained = rewardsModels?.Where(x => x.RewardType == RewardType.Currency)?.Sum(x => x.Quantity) ?? 0;
                trapResponse.currentCoins = playerTowerProgress.PlayerData.gold;
                trapResponse.MinigameRewardModels = roomData.MinigameRewardModels?.Select(x => (MinigameRewardModel)x.Clone())?.ToArray();
            }

            // If the index is below that matrix lenght, plus another step. If not, finish the minigame
            if (currentStep < roomData.TrapData.TrapMatrix.Length) {
                currentStep++;
                trapResponse.step = currentStep;
                roomProgress.roomRegisterData[stepKey] = currentStep;
            } 
            else roomProgress.IsCompleted = true;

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


        /// <summary> Handles the Rock-Paper-Scissor request. </summary>
        /// <param name="_warriorsCount"> SETTED FIRST TIME. The amount that the user expect to guess</param>
        /// <param name="_warriorIndex"> SET IN EACH CALL BEFORE THE FIRST ONE. The selection index of the player.</param>
        /// <param name="_playerTowerProgress">The <see cref="PlayerTowerProgress"/> object.</param>
        /// <returns>A <see cref="RPSResponse"/> object with the request result, the minigame result and the rewards if exists.</returns>
        public static (TSWResponse _tswResponse, PlayerTowerProgress _playerTowerProgress) TSWUtility(
            byte? _warriorsCount, byte? _warriorIndex, PlayerTowerProgress _playerTowerProgress) 
        {
            // Define the keys used to get the roomRegisterData of the current floor
            var quantityDefinedKey = "QuantityDefined";
            var playerWarriorsKey = "PlayedWarriors";
            var bombKey = "BombIndex";
            var warriorsGrid = "WarriorsGrid";
            var warriorsBombLenght = "WarriorsBombLenght";

            var roomProgress = _playerTowerProgress.TowerProgress[_playerTowerProgress.CurrentFloor];
            var currentRoom = _playerTowerProgress.TowerMap.floors[_playerTowerProgress.CurrentFloor].RoomData[roomProgress.SelectedRoom];

            // If the minigame was completed before, return the registered data in that room
            if (roomProgress.IsCompleted) 
                return MakeResponse(_message: "<color=yellow>The room was completed before. Check the request calls</color>");
            

            // ## Configure Minigame Phase ##
            // If the register data has not the key of the current progress, register it since the start line (-1 value)
            if (roomProgress.roomRegisterData == null) {
                roomProgress.roomRegisterData = new();
                roomProgress.IsCompleted = false;
                roomProgress.MinigameResultData = new MinigameResultData() { MinigameType = MinigameType.TheStrawWarriors };

                // Get the warriors lenght considering the grid. If the lenght is less than 2, set the lenght as 2
                var grid = currentRoom.MinigameData.theStrawWarriorsModel.warriorsGrid;
                var gridLenght = grid.WarriorsCount();
                if (gridLenght < 2) { 
                    gridLenght = 2;
                    grid.SetWarriorsGrid(new(2, 1)); 
                }

                // Get the bomb lenght considering the model. If the lenght is less than warriors lenght, set the lenght as warrior lenght less 1
                var bombLenght = currentRoom.MinigameData.theStrawWarriorsModel.bombWarriors;
                if (bombLenght >= gridLenght) bombLenght = (byte)(gridLenght - 1);

                // Get randomly the warriors bomb index
                var bombWarriors = new List<byte>(Enumerable.Range(0, (byte)gridLenght)
                    ?.Select(x => (byte)x))
                    ?.MixUp()
                    ?.Take(currentRoom.MinigameData.theStrawWarriorsModel.bombWarriors)
                    ?.OrderBy(x => x);

                // Register necesary data of the room
                roomProgress.roomRegisterData.Add(playerWarriorsKey, new List<byte>()); 
                roomProgress.roomRegisterData.Add(quantityDefinedKey, _warriorsCount);
                roomProgress.roomRegisterData.Add(warriorsGrid, grid);
                roomProgress.roomRegisterData.Add(warriorsBombLenght, bombLenght);
                roomProgress.roomRegisterData.Add(bombKey, bombWarriors.ToArray());
                return MakeResponse();
            }

            // ## Determine the Warriors Count Phase ##
            if (roomProgress.roomRegisterData.ContainsKey(quantityDefinedKey) && roomProgress.roomRegisterData[quantityDefinedKey] == null) { 
                roomProgress.roomRegisterData[quantityDefinedKey] = _warriorsCount ?? 1;
                return MakeResponse();
            }

            // ## Select Warrior Phase ##
            var quantityDefined = (byte)roomProgress.roomRegisterData[quantityDefinedKey];
            var playedWarrior = (List<byte>)roomProgress.roomRegisterData[playerWarriorsKey];
            var selectedBombWarriors = (byte[])roomProgress.roomRegisterData[bombKey];

            // In the case that a warrior is selected, check if this is previosuly registered
            if (_warriorIndex.HasValue) {
                // Check if the warrior asociated with the index pressed was added before to the played warriors list
                if (playedWarrior.Contains(_warriorIndex.Value)) {
                    roomProgress.MinigameResultData.MinigameResult = MinigameResult.Indeterminated;
                    return MakeResponse(
                        _responseState: ResponseState.Indeterminated,
                        _message: "<color=yellow>The warrior asociated with the index pressed was added before to the played warriors list.</color>\n<color=yellow>Nothing will happen</color>");
                }

                var bombResult = !selectedBombWarriors.Contains(_warriorIndex.Value) ? MinigameResult.Win : MinigameResult.Lose;

                if (bombResult == MinigameResult.Win) {
                    playedWarrior.Add(_warriorIndex.Value);
                    roomProgress.roomRegisterData[playerWarriorsKey] = playedWarrior;
                    roomProgress.MinigameResultData.MinigameResult = MinigameResult.Win;

                    // If the defeat objective was accomplish, complete the minigame
                    if (playedWarrior.Count >= quantityDefined) { 
                        roomProgress.IsCompleted = true;

                        // Create a new prize list and filter the elements with equal requirements
                        var prizesByDefeats = new List<WarriorsDefeatedPrizeModel>(currentRoom.MinigameData.theStrawWarriorsModel.warriorsDefeatedPrizeModels)
                            ?.GroupBy(x => x.defeatRequiredQuantity)
                            ?.Select(x => x.FirstOrDefault())
                            ?.OrderBy(x => x.defeatRequiredQuantity)
                            ?.ToArray();

                        // Get the last prize with the most defeat required quantity allowed
                        var reward = prizesByDefeats.LastOrDefault(x => x.defeatRequiredQuantity <= playedWarrior.Count);
                        _playerTowerProgress.PlayerData.gold += reward.coinsPrize;

                        return MakeResponse(_prizeModel: reward);
                    }

                    return MakeResponse();
                } 
                else if (bombResult == MinigameResult.Lose) {
                    roomProgress.IsCompleted = true;
                    roomProgress.MinigameResultData.MinigameResult = MinigameResult.Lose;
                    return MakeResponse();
                }
            } 
            
            // If the player send a request without warrior index in selection phase, return an indeterminated state
            else {
                roomProgress.MinigameResultData.MinigameResult = MinigameResult.Indeterminated;
                return MakeResponse(_message: "<color=yellow>The pressed warrior submit a null index.</color> \n<color=yellow>Nothing will happen</color>");
            }

            return MakeResponse();

            #region TSWUtility - Internal
            // The basic response of this function
            (TSWResponse _tswResponse, PlayerTowerProgress _playerTowerProgress) MakeResponse(ResponseState _responseState = ResponseState.Success, string _message = null, WarriorsDefeatedPrizeModel _prizeModel = null) 
                =>
                (_tswResponse: new TSWResponse() {
                    responseState = _responseState,
                    message = _message,
                    warriorsDefeatedPrizeModel = _prizeModel,

                    isMinigameFinished = roomProgress?.IsCompleted ?? false,
                    MinigameResult = roomProgress?.MinigameResultData?.MinigameResult ?? MinigameResult.Indeterminated,

                    quantityDefinedToDefeat = Convert.ToByte(roomProgress?.roomRegisterData?[quantityDefinedKey]),
                    warriorsGrid = (WarriorsGrid)roomProgress?.roomRegisterData?[warriorsGrid],
                    warriorsBombLenght = Convert.ToByte(roomProgress?.roomRegisterData?[warriorsBombLenght]),
                    playedWarriors = roomProgress?.roomRegisterData?[playerWarriorsKey] as List<byte>,
                },
                _playerTowerProgress: _playerTowerProgress);
            #endregion TSWUtility - Internal
        }

        /// <summary> Set player values according the rewards got in the minigame </summary>
        /// <param name="_playerTowerProgres">Player's
        private static void SetMinigameRewards(PlayerTowerProgress _playerTowerProgres, MinigameRewardModel[] _minigameRewards) {
            if (_minigameRewards != null)
                foreach (var rewardModel in _minigameRewards) 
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
        #endregion
    }
}