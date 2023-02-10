using System;
using System.Collections.Generic;
using System.Linq;

namespace _DiceTower.Scripts.DataClasses.SharedModels
{
    public static class ServerUtilities
    {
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

        private static RoomData GetRandomRoom(List<RoomData> rooms)
        {
            Random r = new Random();
            int index = r.Next(0, rooms.Count);
            return rooms[index];
        }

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

        public static ( NPCResponse, PlayerTowerProgress) NpcUtility(NPCDecision npcChoice,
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

                    playerTowerProgress.PlayerData.gold += difference;

                    if (difference >= 0)
                    {
                        enemies[i].stats.health -= 1 + difference;
                        if (enemies[i].stats.health <= 0)
                        {
                            enemies[i].stats.isAlive = false;
                        }
                    }

                    m++;
                    if (playerTowerProgress.PlayerData.gold <= 0)
                    {
                        playerTowerProgress.PlayerData.gold = 0;
                        combatResponse.isVictory = false;
                        break;
                    }
                }
            }

            combatResponse.diceResults = diceResponses.ToArray();
            if (playerTowerProgress.PlayerData.gold <= 0) return (combatResponse, playerTowerProgress);

            if (roomData.RoomType == RoomType.Boss && AreAllEnemiesKilled(enemies))
            {
                combatResponse.isVictory = true;
            }

            if (roomData.RoomType == RoomType.Combat)
            {
                combatResponse.isVictory = true;
            }

            return (combatResponse, playerTowerProgress);

            bool AreAllEnemiesKilled(List<EnemyData> enemyData)
            {
                return enemyData.FirstOrDefault(x => x.stats.isAlive) == null;
            }
        }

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


        public static TrapFloor[] CreateTrap(int size)
        {
            TrapFloor[] trapMatrix = new TrapFloor[size];
            for (int i = 0; i < trapMatrix.Length; i++)
            {
                trapMatrix[i] = new TrapFloor();
                trapMatrix[i].Traps = new TrapOptions[size];
                Random random = new Random();
                int trapOptionAmount = Enum.GetNames(typeof(TrapOptions)).Length;
                int initValue = random.Next(0, trapOptionAmount);

                for (int j = 0; j < trapMatrix[i].Traps.Length; j++)
                {
                    trapMatrix[i].Traps[j] = (TrapOptions)((initValue + j) % trapOptionAmount);
                }
            }

            return trapMatrix;
        }

        public static ( TrapResponse trapResponse, PlayerTowerProgress _playerTowerProgress) TrapUtility(int tile,
            int step, PlayerTowerProgress playerTowerProgress)
        {
            int roomIndex = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].SelectedRoom;
            RoomData roomData = playerTowerProgress.TowerMap.floors[playerTowerProgress.CurrentFloor]
                .RoomData[roomIndex];

            TrapResponse trapResponse = new TrapResponse();

            roomData.TrapData.TrapMatrix ??= CreateTrap(3);

            if (step != playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step)
            {
                trapResponse.responseState = ResponseState.Error;
                trapResponse.step = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step;
                trapResponse.message =
                    $"The step number is different to player step, update player step to this{playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step}";
                return (trapResponse, playerTowerProgress);
            }

            if (step >= roomData.TrapData.TrapMatrix.Length)
            {
                trapResponse.responseState = ResponseState.Error;
                trapResponse.step = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step;
                trapResponse.message = $"This trap is already completed";
                return (trapResponse, playerTowerProgress);
            }

            int coins = 0;
            switch (roomData.TrapData
                        .TrapMatrix[playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step]
                        .Traps[tile])
            {
                case TrapOptions.None:
                    break;
                case TrapOptions.Trap:
                    coins--;
                    break;
                case TrapOptions.Reward:
                    coins++;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            playerTowerProgress.PlayerData.gold += coins;

            trapResponse.Floor = roomData.TrapData
                .TrapMatrix[playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step];
            playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step++;

            trapResponse.coinsObtained = coins;
            trapResponse.currentCoins = playerTowerProgress.PlayerData.gold;
            trapResponse.step = playerTowerProgress.TowerProgress[playerTowerProgress.CurrentFloor].step;
            return (trapResponse, playerTowerProgress);
        }
    }
}