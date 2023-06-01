using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace DiceTowerNew
{
    public class ServerFunctions
    {
        private readonly IDBHandler _db;

        public ServerFunctions(IDBHandler db)
        {
            _db = db;
        }

        public S2C_ReqDiceRoll SendRollDices(C2S_ReqDiceRoll msg)
        {
            var diceResponse = new S2C_ReqDiceRoll();

            var random = new Random();

            // Randomizes the quipment order
            var playerData = _db.GetPlayerData();

            var runEquipment = playerData.Equipment.GetAllEquipment().OrderBy(x => random.Next()).ToList();

            var equipments = _db.GetEquipmentsData();

            var diceData = new (Die, Effect)[msg.DiceCount];

            for (int i = 0; i < msg.DiceCount; i++)
            {
                var item = runEquipment.ElementAt(i);
                UnityEngine.Debug.Log(item);

                var equipment = equipments[item.Key][item.Value];

                var die = equipment.Dices[random.Next(0, 6)];

                diceData[i] = (die, equipment.Effect);
            }

            diceResponse.Dice = diceData;

            diceResponse.Set = GetHighestPossibleValidSet(diceResponse.Dice);
            diceResponse.Success = ErrorCode.Success;

            _db.WritePlayerCurrentDices(diceData);


            return diceResponse;
        }

        private SetType GetHighestPossibleValidSet((Die, Effect)[] dices)
        {
            // do the calculations for the possible set,

            return SetType.None;
        }

        public S2C_ReqTower SendTower(C2S_ReqTower msg)
        {
            // TODO: the real behavior is: if the tower doesn't exist, generate one, if exist get that data from playfab and return it.
            var response = new S2C_ReqTower();

            var random = new Random();

            var floorsCount = 1;// random.Next(3, 7);

            var towerInfo = _db.GetCurrentTowerInfo();

            if (towerInfo == null)
            {
                towerInfo = new TowerInfo()
                {
                    Type = msg.Type,
                    Floors = new TowerFloorInfo[floorsCount]
                };

                var roomData = new IRoomBaseData[floorsCount][];

                for (int i = 0; i < towerInfo.Floors.Length; i++)
                {
                    var floor = default(TowerFloorInfo);

                    //if (i < towerInfo.Floors.Length - 1)
                    {
                        // fix, from 1 to 3
                        var roomsCount = random.Next(0, 3);

                        // remove the "+3"
                        var count = roomsCount + 3;

                        var roomsTypes = new RoomType[count];

                        roomData[i] = new IRoomBaseData[count];

                        for (int j = 0; j < roomsCount; j++)
                        {
                            roomsTypes[j] = (RoomType)random.Next(0, 3); // put this be the number of rooms (4)
                        }

                        // remove this, testing only.
                        roomsTypes[roomsTypes.Length - 1] = RoomType.Combat;
                        roomsTypes[roomsTypes.Length - 2] = RoomType.Treasure;
                        roomsTypes[roomsTypes.Length - 3] = RoomType.PVP;

                        floor = new TowerFloorInfo() { RoomTypes = roomsTypes };
                    }
                    //else
                    //{
                    //    roomData[i] = new IRoomBaseData[1];

                    //    floor = new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.Boss } };
                    //}

                    towerInfo.Floors[i] = floor;
                }

                _db.WriteRoomsData(roomData);
            }

            // Map Configuration
            response.TowerInfo = towerInfo;

            _db.WriteCurrentTowerInfo(towerInfo);

            var floorInfo = _db.GetCurrentFloorInfo();

            response.FloorInfo = floorInfo;

            response.Success = ErrorCode.Success;

            return response;
        }

        public S2C_ReqTowerNextFloor SendTowerNextFloor()
        {
            var res = new S2C_ReqTowerNextFloor();

            var floorInfo = _db.GetCurrentFloorInfo();
            var towerInfo = _db.GetCurrentTowerInfo();

            if (floorInfo.FloorIndex + 1 < towerInfo.Floors.Length)
            {
                floorInfo.FloorIndex++;
            }
            else
            {
                floorInfo.FloorIndex = 0;
                res.IsTowerComplete = true;
            }

            _db.WriteFloorInfo(floorInfo.FloorIndex, floorInfo.RoomIndex);

            res.Success = ErrorCode.Success;

            res.FloorIndex = floorInfo.FloorIndex;

            return res;
        }

        public S2C_RunSummary SendEndRun()
        {
            var runData = _db.GetPlayerRunData();

            var currency = _db.GetCurrency();

            var runResult = new RunResult()
            {
                IsPlayerWin = runData.IsRunWin,
                TotalEnemiesBeaten = runData.TotalEnemiesBeaten,
                Rewards = runData.RewardsObtained.ToArray(),
                TotalCoins = currency[CurrencyType.CO],

            };

            var response = new S2C_RunSummary()
            {
                Result = runResult,

                Success = ErrorCode.Success,
            };

            var playerData = _db.GetPlayerData();
            playerData.Equipment = runData.Equipment;

            _db.WritePlayerData(playerData);

            // restart
            _db.RestartRunData();

            return response;
        }

        public S2C_ReqGeneratedRoom SendGeneratedRoom(C2S_ReqGeneratedRoom msg)
        {
            var random = new Random();

            var response = new S2C_ReqGeneratedRoom();

            var rooms = _db.GetCurrentRooms();

            var rundata = _db.GetPlayerRunData();

            var floorIndex = msg.FloorInfo.FloorIndex;
            var roomIndex = msg.FloorInfo.RoomIndex;

            var room = rooms[floorIndex][roomIndex];

            if (room == null)
            {
                var towerInfo = _db.GetCurrentTowerInfo();

                var towerLayout = _db.GetTowerLayoutInfo(towerInfo.Type);

                var roomType = towerInfo.Floors[floorIndex].RoomTypes[roomIndex];

                switch (roomType)
                {
                    case RoomType.Combat:
                        {
                            var randomRooms = UnityEngine.Random.Range(1, 5);
                            var enemies = new NonHumanEnemyData[randomRooms];

                            for (int i = 0; i < randomRooms; i++)
                            {
                                var index = random.Next(0, towerLayout.EnemiesRaces.Length);
                                var race = towerLayout.EnemiesRaces[index];

                                // TODO: Remove this 'if', and get the enemyData from another method
                                if (race == EnemyRaceType.Goblin)
                                {
                                    enemies[i] = new GoblinEnemyData(i);
                                }
                            }

                            var currency = _db.GetCurrency();

                            // Register the starting coins quantity that the player has when enter to the room
                            rundata.RoomStartingCoins = currency[CurrencyType.CO];

                            // Register the initial bet when the room is generated
                            rundata.Bet = new()
                            {
                                InitialBet = enemies.Sum(x => x.PlayerCoinsToBet)
                            };

                            // Save the difference of the current coins and the initial bet
                            var coinsAmount = currency[CurrencyType.CO] - rundata.Bet.InitialBet;

                            _db.WriteCurrency(CurrencyType.CO, coinsAmount);

                            rundata.TotalCoins = coinsAmount;

                            room = new CombatRoomData()
                            {
                                Enemies = enemies
                            };

                            _db.WriteCurrentEnemiesInCombat(enemies.Select(x => x.Race).ToArray());
                        }
                        break;
                    case RoomType.Treasure:
                        room = new TreasureRoomData()
                        {
                            // Prizes might depend of the tower.
                        };
                        break;
                    case RoomType.NPC:
                        room = new NPCRoomData()
                        {

                        };
                        break;
                    case RoomType.Trap:
                        room = new TrapRoomData()
                        {

                        };
                        break;
                    case RoomType.Boss:
                        {
                            var boss = default(NonHumanEnemyData);

                            // TODO: remove this if.
                            if (towerLayout.Boss == BossRaceType.Warlock)
                            {
                                boss = new WarlockBossEnemyData();

                                room = new WarlockBossRoomData()
                                {
                                    Boss = (WarlockBossEnemyData)boss
                                };
                            }


                            var currency = _db.GetCurrency();
                            // Register the starting coins quantity that the player has when enter to the room
                            rundata.RoomStartingCoins = currency[CurrencyType.CO];

                            // Register the initial bet when the room is generated
                            rundata.Bet = new()
                            {
                                InitialBet = boss.PlayerCoinsToBet
                            };
                        }
                        break;
                    case RoomType.PVP:
                        room = new PVPRoomData();

                        var pvpRoom = (PVPRoomData)room;
                        pvpRoom.PVPPlayerData = _db.FindPVPEnemyData(pvpRoom.TotalDiceCount);

                        break;
                }

                rooms[floorIndex][roomIndex] = room;

                _db.WriteRoomsData(rooms);
            }


            //TODO: ---- Remove this, life should not be restarted!---------------
            rundata.Life = 20;
            //-------------------------
            rundata.RoomStartingLife = rundata.Life;

            _db.WriteFloorInfo(floorIndex, roomIndex);
            _db.WritePlayerRunData(rundata);

            response.Room = room;
            response.Success = ErrorCode.Success;

            return response;
        }

        public S2C_ReqDoubleBet SendDoublingBetResult(C2S_ReqDoubleBet msg)
        {
            var runData = _db.GetPlayerRunData();

            // Check if the runData or its Bet field have values before use them
            if (runData is not null and { Bet: not null })
            {
                // Register to the RunPlayerData if the bet was doubled or not
                runData.Bet.IsBetDoubled = msg.IsBetDoubled;

                if (runData.Bet.IsBetDoubled)
                {
                    var roomData = _db.GetCurrentRoomData();

                    switch (roomData)
                    {
                        case CombatRoomData combatRoomData:
                            Array.ForEach(combatRoomData.Enemies, x => x.OnDoubleBet());
                            break;

                        case PVPRoomData pvpRoomData:
                            pvpRoomData.PVPPlayerData.OnDoubleBet();
                            break;
                    }
                    _db.WriteCurrentRoomData(roomData);

                    var currency = _db.GetCurrency();

                    // Less the same initial quantity instead the doubled coin value
                    var coinsAmount = currency[CurrencyType.CO] - runData.Bet.InitialBet;
                    runData.TotalCoins = coinsAmount;

                    _db.WriteCurrency(CurrencyType.CO, coinsAmount);
                }
                _db.WritePlayerRunData(runData);

                return new S2C_ReqDoubleBet()
                {
                    Bet = runData.Bet,
                    Success = ErrorCode.Success
                };
            }

            // If not, return the response only (TODO: return error?)
            else return new S2C_ReqDoubleBet()
            {
                ErrorMessage = "The initial bet was not set before. It's not possible double the bet",
                Success = ErrorCode.Fail
            };
        }

        public S2C_ReqPairsComparison SendComparePair(C2S_ReqPairsComparison msg)
        {
            var response = new S2C_ReqPairsComparison(msg.Pairs.Length);

            var currentRoom = _db.GetCurrentRoomData();
            var runData = _db.GetPlayerRunData();
            runData.RoundStartLife = runData.Life;

            for (int i = 0; i < msg.Pairs.Length; i++)
            {
                var pair = msg.Pairs[i];

                var compare = GetCompareResult(currentRoom, pair);

                if (compare != null)
                {
                    response.Results[i] = compare;

                    if (compare.IsWin)
                    {
                        UnityEngine.Debug.Log("Weakness advantage: " + compare.WeaknessAdvantage);
                        // Remove enemy
                    }
                    else
                    {
                        runData.Life = Math.Clamp(runData.Life - compare.Difference, 0, 30);
                        // decrease player health with diff
                    }
                }
                else
                {
                    return new S2C_ReqPairsComparison(0) { Success = ErrorCode.Fail };
                }
            }

            _db.WritePlayerRunData(runData);

            response.Success = ErrorCode.Success;

            return response;
        }

        private PairCompareResultBase GetCompareResult(IRoomBaseData currentRoom, PairCompare pair)
        {
            switch (currentRoom)
            {
                case CombatRoomData combatRoom:
                    var enemy = combatRoom?.Enemies?.FirstOrDefault(x => x.EnemyIndex == pair.EnemyIndex);

                    // If the enemy is not null and is an IDiceEnemyData, get the value of the die that before was hidden
                    if (enemy is not null and IDiceEnemyData)
                    {
                        pair.EnemyDiceAndThresholdValue = (enemy as IDiceAndThresholdBaseEnemyData).GetDiceAndThresholdValue(pair.EnemyDiceAndThresholdIndex) ?? 0;
                    }
                    else if (enemy is not null and IThresholdEnemyData)
                    {
                        pair.EnemyDiceAndThresholdValue = (enemy as IThresholdEnemyData).GetDiceAndThresholdValue(pair.EnemyDiceAndThresholdIndex) ?? 0;
                    }
                    return GetThresholdComp(pair);
            }

            switch (pair.CompType)
            {
                case ComparisonType.Threshold:
                    return GetThresholdComp(pair);
                case ComparisonType.Evenness:
                    break;
                default:
                    break;
            }

            return null;
        }

        private PairCompareResultBase GetThresholdComp(PairCompare pair)
        {
            var enemy = _db.GetCurrentEnemiesInCombat()[pair.EnemyIndex];
            var weakness = _db.GetEnemyWeakness(enemy);

            var die = _db.GetPlayerCurrentDices()[pair.PlayerDieIndex];

            if (die.Item1.DieValue != pair.PlayerDieValue)
            {
                throw new Exception("Fatal error, player dice is not the same!");
            }

            var playerDieEffect = die.Item2;

            UnityEngine.Debug.Log("player Die effect: " + playerDieEffect);
            var effectAdvantage = weakness == playerDieEffect ? 1 : 0;

            var diff = pair.EnemyDiceAndThresholdValue - (die.Item1.DieValue + effectAdvantage);

            return new PairCompareThreshold()
            {
                Difference = Math.Abs(diff),
                Result = (PairCompareResultType)Math.Sign(diff),
                PairCompare = pair,
                WeaknessAdvantage = effectAdvantage
            };
        }

        public S2C_ReqRewards SendRewards(C2S_ReqRewards msg)
        {
            var response = new S2C_ReqRewards();

            for (int i = 0; i < msg.RewardsInfo.Length; i++)
            {
                // fix this.
                response.Rewards.Add(msg.RewardsInfo[i]);
            }


            response.Success = ErrorCode.Success;

            return response;
        }

        public S2C_PlayerRunData SendPlayerRunData()
        {
            var response = new S2C_PlayerRunData()
            {
                RunData = _db.GetPlayerRunData(),
                Success = ErrorCode.Success
            };

            return response;
        }

        public S2C_PlayerData SendPlayerData()
        {
            var response = new S2C_PlayerData()
            {
                Data = _db.GetPlayerData(),
                Success = ErrorCode.Success
            };

            return response;
        }

        // TODO: this should be called "SendRoom Result, and let the server figure out which room the player is playing"
        public S2C_ReqRoomResult SendCombatRoomResult()
        {
            var response = new S2C_ReqRoomResult();

            var playerRunData = _db.GetPlayerRunData();

            var data = _db.GetCurrentRoomData() as CombatRoomData;
            var currencyData = _db.GetCurrency();

            var earnedCoins = 0;
            var rewards = default(RewardInfo[]);

            bool isPlayerAlive = playerRunData.Life > 0;

            // If the player still alive, recover the bet coins and get the same quantity (if the bet was not doubled) or
            // a random reward according (if the bet was doubled)
            if (isPlayerAlive)
            {
                // If the bet is doubled, get a reward between equipment or the same bet quantity
                if (playerRunData.Bet.IsBetDoubled)
                {
                    var randomReward = GetRandomReward();
                    rewards = new RewardInfo[] { randomReward };

                    // Recover the bet coins
                    earnedCoins = playerRunData.Bet.GetBet;

                    // If the random reward is currency, get the same quantity bet
                    if (randomReward is CurrencyReward)
                    {
                        earnedCoins += playerRunData.Bet.GetBet;
                    }
                    else
                    {
                        if (randomReward is EquipmentReward)
                        {
                            var equipment = randomReward as EquipmentReward;

                            UnityEngine.Debug.Log("Unlocks equipment!");
                            _db.WriteUnlockedEquipment(equipment.Type, equipment.Value);
                        }

                        playerRunData.RewardsObtained.Add(randomReward);
                    }
                }
                else
                {
                    // Recover the bet coins and get the same quantity too
                    earnedCoins = playerRunData.Bet.GetBet * 2;
                }

                playerRunData.TotalEnemiesBeaten += data.Enemies.Length;

                // Get back the bet coins and add the earned ones
                currencyData[CurrencyType.CO] += earnedCoins;

                // Save every currency modification
                _db.WriteCurrency(CurrencyType.CO, currencyData[CurrencyType.CO]);
            }


            response.ResultInfo = new CombatRoomResult()
            {
                IsPlayerWin = isPlayerAlive,
                TotalCoins = currencyData[CurrencyType.CO],
                EnemiesBeaten = data.Enemies.Length,
                CoinsObtained = earnedCoins - playerRunData.Bet.GetBet, // Get the real coins obtened without consider the bet
                LostCoins = -playerRunData.Bet.GetBet, // The quantity of lost coins is the bet in negative
                TotalLife = playerRunData.Life,
                RoomStartingLife = playerRunData.RoomStartingLife,
                RoomStartingCoins = playerRunData.RoomStartingCoins,
                Bet = playerRunData.Bet,
                Rewards = rewards
            };

            response.Success = ErrorCode.Success;

            _db.WritePlayerRunData(playerRunData);

            return response;
        }

        public S2C_ResponseBase SendAddCurrency(C2S_ReqAddCurrency msg)
        {
            var currencies = _db.GetCurrency();

            _db.WriteCurrency(msg.Type, currencies[msg.Type] + msg.Amount);

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        private RewardInfo GetRandomReward()
        {
            var random = new Random();


            var types = Enum.GetValues(typeof(RewardType));


            var rewardType = RewardType.Equipment;// (RewardType)types.GetValue(random.Next(1, types.Length));
            var reward = default(RewardInfo);

            if (rewardType == RewardType.Equipment)
            {
                var equipmentLength = Enum.GetValues(typeof(EquipmentType)).Length;

                var type = (EquipmentType)random.Next(0, equipmentLength);
                var equipValue = Utils.GetEquipmentEnum(type);
                var value = 1;
                var level = _db.GetEquipmentsData()[type][value].Level;

                reward = new EquipmentReward()
                {
                    Type = type,
                    Value = value,
                    Level = level,
                    Name = Utils.GetEquipmentValue(type, value)
                };
            }
            else if (rewardType == RewardType.Currency)
            {
                var length = Enum.GetValues(typeof(CurrencyType)).Length;

                // for now let it be, coins
                var type = CurrencyType.CO; //(CurrencyType)random.Next(1, length);

                reward = new CurrencyReward() { Type = type };

            }

            return reward;
        }

        public S2C_ReqUnlockedEquipments SendUnlockedEquipments()
        {
            var equipment = _db.GetEquipmentsData();
            var totalEquipment = new Dictionary<EquipmentType, int>();

            for (int i = 0; i < equipment.Count; i++)
            {
                var item = equipment.ElementAt(i);
                totalEquipment.Add(item.Key, item.Value.Count);
            }

            return new S2C_ReqUnlockedEquipments()
            {
                UnlockedEquipment = _db.GetUnlockedEquipment().ToArray(),
                AllEquipmentCount = totalEquipment,
                Success = ErrorCode.Success
            };
        }

        public S2C_ResponseBase SendTowerInfo()
        {
            return null;
        }

        // TODO: the player run data needs to be notified of this change.
        public S2C_ResponseBase SendReplaceEquipment(C2S_EquipmentValue msg)
        {
            var playerData = _db.GetPlayerData();

            playerData.Equipment.SetEquipment(msg.Type, msg.EquipValue);

            _db.WritePlayerData(playerData);

            _db.WriteUnlockedEquipment(msg.Type, msg.EquipValue);

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public S2C_ReqCurrency SendReqPlayerCurrency()
        {
            var playerRunData = _db.GetPlayerRunData();
            var response = new S2C_ReqCurrency()
            {
                Currency = _db.GetCurrency(),
                Life = playerRunData.Life,
                Success = ErrorCode.Success,
            };

            return response;
        }

        public S2C_ResponseBase SendUpgradeEquipment(C2S_EquipmentValue msg)
        {
            var currencies = _db.GetCurrency();
            var cost = _db.GetEquipUpgradeCost(msg.Type, msg.EquipValue);

            bool canUpgrade = true;

            for (int i = 0; i < cost.Currencies.Count; i++)
            {
                var currency = cost.Currencies[i];
                var type = currency.Item1;
                var amount = currency.Item2;
                var currentAmount = currencies[type];

                currentAmount -= amount;

                // TODO: This should be only one call
                _db.WriteCurrency(CurrencyType.CO, currentAmount);
            }

            for (int i = 0; i < cost.Resources.Count; i++)
            {
                // TODO: decrease player resources.
            }

            if (canUpgrade)
            {
                _db.WriteUpgradeEquipment(msg.Type, msg.EquipValue);
            }

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public S2C_ReqEquipmentCost SendEquipmentCost(C2S_EquipmentValue msg)
        {
            var response = new S2C_ReqEquipmentCost()
            {
                Cost = _db.GetEquipUpgradeCost(msg.Type, msg.EquipValue),
                EquipmentType = msg.Type, // Maybe not needed to be sent?
                Value = msg.EquipValue,   // Maybe not needed to be sent?
                PlayerCoins = _db.GetCurrency()[CurrencyType.CO] // Maybe not needed to be sent?
            };

            response.Success = ErrorCode.Success;

            return response;
        }

        public S2C_ReqEquipment SendNewEquipment(C2S_EquipmentValue msg)
        {
            var playerData = _db.GetPlayerData();
            var allPlayerEquipment = playerData.Equipment.GetAllEquipment();
            var equipmentSelected = allPlayerEquipment.FirstOrDefault(e => e.Key == msg.Type);

            var equipmentsDB = _db.GetEquipmentsData();
            var currentEquipment = equipmentsDB[equipmentSelected.Key][equipmentSelected.Value];

            List<Equipment> allEquipments = new List<Equipment>();
            allEquipments.Clear();

            for (int i = 0; i < allPlayerEquipment.Length; i++)
            {
                allEquipments.Add(equipmentsDB[allPlayerEquipment[i].Key][allPlayerEquipment[i].Value]);
            }

            //EquipmentDBRoulette
            var equipmentDBRoulette = _db.GetRouletteData();
            var equipmentReward = equipmentDBRoulette[msg.EquipValue];

            var response = new S2C_ReqEquipment()
            {
                EquipmentReward = new EquipmentReward()
                {
                    Type = equipmentReward.EquipmentType,
                    Value = equipmentReward.EquipValue,
                    Level = equipmentReward.Level,
                    Dices = equipmentReward.Dices,
                    Effect = equipmentReward.Effect,
                },
                CurrentSwordEquipment = currentEquipment,
                playerCurrentEquipment = allEquipments,

                Success = ErrorCode.Success
            };

            return response;
        }

    }
}