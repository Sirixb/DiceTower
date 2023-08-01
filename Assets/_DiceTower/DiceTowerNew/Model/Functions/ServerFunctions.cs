using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceTowerNew
{
    public partial class ServerFunctions
    {
        private readonly IDBHandler _db;

        public ServerFunctions(IDBHandler db)
        {
            _db = db;
        }

        public void ReqSaveData()
        {
            _db.SaveCurrentState();
        }

        public S2C_ReqCurrentRunEquipment GetRunEquipment()
        {
            var playerData = _db.GetPlayerData();
            var combatRoomData = _db.GetCurrentRoomData() as CombatBaseData;
            var equipments = _db.GetEquipmentsData();

            // Get current Equipment
            var runEquipment = playerData.Equipment.GetAllEquipment().ToList();
            // Add equipment data to list then return
            List<Equipment> runEquipmentData = new List<Equipment>();
            for (int i = 0; i < runEquipment.Count; i++)
            {
                runEquipmentData.Add(equipments[runEquipment[i].Key][runEquipment[i].Value]);
            }
            
            return new S2C_ReqCurrentRunEquipment { equipment = runEquipmentData , Success = ErrorCode.Success};
        } 

        public S2C_ReqDiceRoll SendRollDices(C2S_ReqDiceRoll msg)
        {
            var diceResponse = new S2C_ReqDiceRoll();
            var random = new Random();

            var playerData = _db.GetPlayerData();
            var combatRoomData = _db.GetCurrentRoomData() as CombatBaseData;
            var equipments = _db.GetEquipmentsData();
            var isFirstRoll = combatRoomData.IsUsingGenerateRoomDice;

            #region No-intuition implementation. This implementation is used because intuition is not implemented yet.
            EnemyBaseData[] enemies = null;
            if (combatRoomData.IsUsingGenerateRoomDice)
            {
                combatRoomData.UseOnRollDiceValues();
                enemies = _db.GetCurrentEnemiesInCombat();
            }
            else
            {
                enemies = UpdateEnemyEquipment(combatRoomData);
                _db.WriteCurrentRoomData(combatRoomData);
            }
            #endregion No-intuition implementation

            // Randomizes the quipment order
            var runEquipment = playerData.Equipment.GetAllEquipment().OrderBy(x => random.Next()).ToList();
            if (_db.GetIsFTUE())
            {
                runEquipment = playerData.Equipment.GetAllEquipment().ToList();
            }


            UnityEngine.Debug.Log("Current dice count: " + combatRoomData.CurrentDiceCount);

            // Determine the number of dices to roll according the number of enemies and their dices.
            var diceData = new (Die, Effect)[combatRoomData.CurrentDiceCount];
            List<Equipment> equipmentTurn = new();
            int randomFacePosition = 0;
            var extraDiceData = new Equipment3D[combatRoomData.CurrentDiceCount];
            for (int i = 0; i < diceData.Length; i++)
            {
                var item = runEquipment.ElementAt(i);
                UnityEngine.Debug.Log(item);

                var equipment = equipments[item.Key][item.Value];
                randomFacePosition = random.Next(0, 6);

                var dieValue = equipment.Dices[randomFacePosition];
                equipmentTurn.Add(equipment.Clone<Equipment>());

                extraDiceData[i] = new Equipment3D(
                    i,
                    equipment.EquipmentType,
                    equipment.Dices,
                    randomFacePosition,
                    dieValue,
                    EntityDiceType.Player,
                    equipment.Effect,
                    equipment.ElementMultiplier);

                diceData[i] = (dieValue, equipment.Effect);
            }

            if (_db.GetIsFTUE())
            {
                // The minimum die value to the player will be a random number between 4 and 6.
                for (int i = 0; i < equipmentTurn.Count; i++)
                {
                    var equipment = equipmentTurn[i];
                    for (int j = 0; j < equipment.Dices.Length; j++)
                    {
                        if (equipment.Dices[j].DieValue <= 3)
                        {
                            equipment.Dices[j] = new Die() { DieValue = new Random().Next(4, 7) };
                        }
                    }

                    var dieValue = equipment.Dices[randomFacePosition];

                    extraDiceData[i] = new Equipment3D(
                        i,
                        equipment.EquipmentType,
                        equipment.Dices,
                        randomFacePosition,
                        dieValue,
                        EntityDiceType.Player,
                        equipment.Effect,
                        equipment.ElementMultiplier);

                    diceData[i] = (dieValue, equipment.Effect);
                }

                //if ((combatRoomData as BossRoomBaseData) != null)
                //{
                //    if (!_db.GetIsGameEventRaisedBefore(GameEvent.OnEnterBossRoom))
                //    {
                //        _db.WriteGameEventRaisedBefore(GameEvent.OnEnterBossRoom);

                //        dieValue = 1;
                //    }
                //    else
                //    {
                //        dieValue = 2;
                //    }
                //}
                //else if ((combatRoomData as CombatRoomData) != null)
                //{
                //    if (!_db.GetIsGameEventRaisedBefore(GameEvent.OnEnterCombatRoom))
                //    {
                //        dieValue = 7;

                //        _db.WriteGameEventRaisedBefore(GameEvent.OnEnterCombatRoom);
                //    }
                //    else
                //    {
                //        dieValue = 1;
                //    }
                //}

                //var zeroDie = new Die() { DieValue = 0 };

                //extraDiceData[0].Faces = new Die[] { zeroDie, zeroDie, zeroDie, zeroDie, zeroDie, zeroDie };
                //diceData[0] = (zeroDie, Effect.None);

                //for (int i = 0; i < enemies[0].EnemyDiceAndThresholds.Length; i++)
                //{
                //    enemies[0].EnemyDiceAndThresholds[i].SetValue(dieValue, i);
                //}

                //--_db.WriteGameEventRaisedBefore(GameEvent.OnPlayerDiceThrown);
            }

            _db.WritePlayerCurrentDices(diceData);

            (Die, Effect)[] originalDice = diceData;
            if (enemies?.Length > 0)
            {
                if (enemies[0] as OrcEnemyData != null && enemies[0].IsAlive)
                {
                    (Die, Effect)[] diePriorityOrder = originalDice;
                    diePriorityOrder = diePriorityOrder?.OrderByDescending(x => x.Item1.DieValue).ToArray();

                    var enemyDiceAndThresholds = enemies
                            ?.Where(x => x.IsAlive)
                            ?.Where(x => x is IDiceAndThresholdBaseEnemyData)
                            ?.SelectMany(x => (x as IDiceAndThresholdBaseEnemyData).EnemyDiceAndThresholds
                                ?.Select(y => (Enemy: x, DieAndThreshold: y))
                                ?.ToArray())
                            ?.OrderByDescending(x => x.DieAndThreshold.CurrentValue)
                            ?.ToList();

                    int firstIndex = 0, secondIndex = 1;

                    if (diePriorityOrder.Length > 3)
                    {
                        if (diePriorityOrder[2].Item1.DieValue + diePriorityOrder[1].Item1.DieValue > enemyDiceAndThresholds[2].DieAndThreshold.CurrentValue)
                        {
                            firstIndex = 1;
                            secondIndex = 2;
                        }
                        else if (diePriorityOrder[1].Item1.DieValue + diePriorityOrder[0].Item1.DieValue > enemyDiceAndThresholds[2].DieAndThreshold.CurrentValue)
                        {
                            firstIndex = 0;
                            secondIndex = 1;
                        }
                        else
                        {
                            firstIndex = 2;
                            secondIndex = 3;
                        }
                    }
                    else if (diePriorityOrder.Length > 2)
                    {
                        if (diePriorityOrder[1].Item1.DieValue + diePriorityOrder[0].Item1.DieValue > enemyDiceAndThresholds[1].DieAndThreshold.CurrentValue)
                        {
                            firstIndex = 0;
                            secondIndex = 1;
                        }
                        else
                        {
                            firstIndex = 2;
                            secondIndex = 3;
                        }
                    }
                    //1
                    firstIndex = originalDice.ToList().IndexOf(diePriorityOrder[firstIndex]);
                    //1
                    secondIndex = originalDice.ToList().IndexOf(diePriorityOrder[secondIndex]);

                    if (firstIndex == secondIndex)
                        secondIndex += 1;

                    diceResponse.mergeDiceIndex = firstIndex;
                    diceResponse.discountDiceIndex = secondIndex;

                    (Die, Effect)[] dieCopy = MergeUIDie(diceData, firstIndex, secondIndex);
                    diceData = dieCopy;
                    MergeDices(firstIndex, secondIndex);
                }
            }

            //if (enemies[0] as OrcEnemyData != null)
            //{
            //    //merge dices now madafaca :V
            //    diceData[0].Item1.DieValue += diceData[1].Item1.DieValue;
            //    List<(Die,Effect)> DieList = diceData.ToList();
            //    DieList.RemoveAt(1);
            //    diceData = DieList.ToArray();
            //}
            _db.WritePlayerCurrentDices(diceData);

            diceResponse.Equipment = equipmentTurn.ToArray();
            diceResponse.DicesInfo = extraDiceData;
            diceResponse.Dice = diceData;
            diceResponse.Set = GetHighestPossibleValidSet(diceResponse.Dice);
            diceResponse.Enemies = enemies;
            diceResponse.WeaknessAdventageValue = extraDiceData.Select(x=>x.ElementMultiplier).ToList();
            diceResponse.Success = ErrorCode.Success;
            diceResponse.CombatBaseData = combatRoomData;
            diceResponse.IsFirstRoll = isFirstRoll;

            return diceResponse;
        }

        public (Die, Effect)[] MergeUIDie((Die, Effect)[] dieCopy, int firstDieIndex, int secondDieIndex)
        {
            dieCopy[firstDieIndex].Item1.DieValue += dieCopy[secondDieIndex].Item1.DieValue;
            List<(Die, Effect)> dieList = dieCopy.ToList();
            dieList.RemoveAt(secondDieIndex);
            return dieList.ToArray();
        }

        public void MergeDices(int firstDiceIndex, int secondDiceIndex)
        {
            var dices = _db.GetPlayerCurrentDices();
            dices[firstDiceIndex] = (new Die() { DieValue = dices[firstDiceIndex].die.DieValue + dices[secondDiceIndex].die.DieValue, IsCritic = dices[firstDiceIndex].die.IsCritic }, dices[firstDiceIndex].effect);
            var diceList = dices.ToList();
            diceList.RemoveAt(secondDiceIndex);
            dices = diceList.ToArray();
            _db.WritePlayerCurrentDices(dices);
        }

        private SetType GetHighestPossibleValidSet((Die, Effect)[] dices)
        {
            // do the calculations for the possible set,
            return SetType.None;
        }

        #region No-intuition implementation. This implementation is used because intuition is not implemented yet.
        private EnemyBaseData[] UpdateEnemyEquipment(CombatBaseData combatBaseData, bool isOnlyDoubling = false)
        {
            EnemyBaseData[] enemies = combatBaseData switch
            {
                CombatRoomData combatData => combatData.Enemies,
                PVPRoomData pvpData => new HumanEnemyData[] { pvpData.NemesisData },
                BossRoomBaseData bossRoomData => new List<EnemyBaseData> { bossRoomData.Boss }.Concat(bossRoomData.CompanionsData)?.ToArray(),
                _ => throw new NotImplementedException(),
            };

            enemies = enemies
                ?.Where(x => x is not null and { IsAlive: true })
                ?.Where(x => x is IDiceEnemyData)
                ?.ToArray();

            enemies
                ?.Select(x => x as IDiceEnemyData)
                ?.ToList()
                ?.ForEach(x => x.UpdateDice(isOnlyDoubling));

            return enemies;
        }
        #endregion No-intuition implementation.

        public S2C_ReqTower SendTower(C2S_ReqTower msg)
        {
            var response = new S2C_ReqTower();
            var playerRunData = _db.GetPlayerRunData();

            if (_db.GetIsFTUE())
            {
                var towerInfo = new TowerInfo()
                {
                    Type = TowerType.Classic,
                    CurrentFloor = 0,
                    Floors = new TowerFloorInfo[]
                    {
                        new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.Combat } },
                        new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.Combat } },
                        new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.PVP } },
                        new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.Combat } },
                        new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.Boss } },
                        //new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.Treasure } },
                    }
                };

                var roomsData = new IRoomBaseData[towerInfo.Floors.Length][];

                for (int i = 0; i < towerInfo.Floors.Length; i++)
                {
                    // 1 since only one room per floor
                    roomsData[i] = new IRoomBaseData[1];
                }

                _db.WriteRoomsData(roomsData);
                _db.WriteCurrentTowerInfo(towerInfo);

                response.TowerInfo = towerInfo;
                response.Success = ErrorCode.Success;
            }
            else
            {
                // TODO: the real behavior is: if the tower doesn't exist, generate one, if exist get that data from playfab and return it.

                var random = new Random();

                var floorsCount = 8;//random.Next(3, 7);

                var towerInfo = _db.GetCurrentTowerInfo();

                var roomTypeProbabilities = new Dictionary<RoomType, float>
                {
                    { RoomType.Combat, 0.6f },
                    { RoomType.PVP, 0.2f },
                    { RoomType.Treasure, 0.1f },
                    { RoomType.NPC, 0.1f },
                };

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

                        if (i < towerInfo.Floors.Length - 1)
                        //if (i < 0)
                        {
                            var roomsCount = random.Next(1, 4);

                            // remove the "+3"
                            var count = roomsCount /* + 3 */;

                            var roomsTypes = new RoomType[count];

                            roomData[i] = new IRoomBaseData[count];

                            for (int j = 0; j < roomsCount; j++)
                            {
                                roomsTypes[j] = GetRandomRoomType(roomTypeProbabilities);//(RoomType)random.Next(0, 3); // put this be the number of rooms (4)
                            }

                            // remove this, testing only.
                            //roomsTypes[roomsTypes.Length - 1] = RoomType.Combat;
                            // roomsTypes[roomsTypes.Length - 2] = RoomType.Treasure;
                            //roomsTypes[roomsTypes.Length - 1] = RoomType.PVP;
                            //roomsTypes[roomsTypes.Length - 1] = RoomType.Treasure;

                            RoomType GetRandomRoomType(Dictionary<RoomType, float> probabilities)
                            {
                                float totalProbability = probabilities.Values.Sum();

                                float randomValue = (float)new Random().NextDouble() * totalProbability;

                                foreach (var kvp in probabilities)
                                {
                                    randomValue -= kvp.Value;
                                    if (randomValue <= 0)
                                    {
                                        return kvp.Key;
                                    }
                                }

                                return RoomType.Combat;
                            }

                            floor = new TowerFloorInfo() { RoomTypes = roomsTypes };
                        }
                        else
                        {
                            roomData[i] = new IRoomBaseData[1];

                            floor = new TowerFloorInfo() { RoomTypes = new RoomType[] { RoomType.Boss } };
                        }

                        towerInfo.Floors[i] = floor;
                    }

                    _db.WriteRoomsData(roomData);
                }

                // Map Configuration
                var floorInfo = _db.GetCurrentFloorInfo();
                response.FloorInfo = floorInfo;
                response.TowerInfo = towerInfo;
                _db.WriteCurrentTowerInfo(towerInfo);

                // Set Player Run Data equipment according the last registered equipment (past runs)
                var playerData = _db.GetPlayerData();
                playerRunData.Equipment = playerData.Equipment;
                playerRunData.TotalCoins = _db.GetCurrency()[CurrencyType.CO];
                playerRunData.Life = 20;
                
                response.Success = ErrorCode.Success;
            }

            playerRunData.SetCompletedRoomDimesion(response.TowerInfo.Floors.Length);
            _db.WritePlayerRunData(playerRunData);
            return response;
        }

        public S2C_ReqTowerNextFloor SendTowerNextFloor()
        {
            var res = new S2C_ReqTowerNextFloor();

            var floorInfo = _db.GetCurrentFloorInfo();
            var towerInfo = _db.GetCurrentTowerInfo();
            var playerRunData = _db.GetPlayerRunData();

            var roomType = towerInfo.Floors[floorInfo.FloorIndex].RoomTypes[floorInfo.RoomIndex];
            playerRunData.SetCompletedRoom(floorInfo.FloorIndex, roomType);

            if (floorInfo.FloorIndex + 1 < towerInfo.Floors.Length)
            {
                floorInfo.FloorIndex++;
            }
            else
            {
                floorInfo.FloorIndex = 0;
                res.IsTowerComplete = true;
                playerRunData.OutCome = Outcome.BossDefeated;
            }

            _db.WritePlayerRunData(playerRunData);
            _db.WriteFloorInfo(floorInfo.FloorIndex, floorInfo.RoomIndex);

            res.Success = ErrorCode.Success;

            res.FloorIndex = floorInfo.FloorIndex;

            return res;
        }

        public S2C_ReqAbortRoom SendAbortRun()
        {
            var playerRunData = _db.GetPlayerRunData();
            playerRunData.OutCome = Outcome.Quit;
            _db.WritePlayerRunData(playerRunData);

            return new S2C_ReqAbortRoom() { Success = ErrorCode.Success, WasSuccessfullyAborted = true };
        }

        public S2C_ReqGeneratedRoom SendGeneratedRoom(C2S_ReqGeneratedRoom msg)
        {
            var random = new Random();

            var response = new S2C_ReqGeneratedRoom();

            var rooms = _db.GetCurrentRooms();

            var rundata = _db.GetPlayerRunData();

            var floorIndex = msg.FloorInfo.FloorIndex;
            var roomIndex = msg.FloorInfo.RoomIndex;
            var towerIndex = msg.FloorInfo.TowerIndex;

            var room = rooms[floorIndex][roomIndex];

            if (room == null)
            {
                var towerInfo = _db.GetCurrentTowerInfo();
                var roomType = towerInfo.Floors[floorIndex].RoomTypes[roomIndex];

                var towerLayout = _db.GetTowerLayoutInfo(towerInfo.Type);

                var currency = _db.GetCurrency();

                rundata.TotalCoins = currency[CurrencyType.CO];
                rundata.RoomStartingCoins = rundata.TotalCoins;

                switch (roomType)
                {
                    case RoomType.Combat:
                        {
                            var enemies = default(NonHumanEnemyData[]);

                            if (_db.GetIsFTUE())
                            {
                                if (floorIndex == 0)
                                {
                                    enemies = new NonHumanEnemyData[] {
                                        new GoblinEnemyData(0,0)
                                    };                                    
                                }
                                else if (floorIndex == 1)
                                {
                                    enemies = new NonHumanEnemyData[]
                                    {
                                        new GoblinEnemyData(0,0),
                                        new GoblinEnemyData(1,0),
                                    };
                                }
                                else if (floorIndex == 3)
                                {
                                    enemies = new NonHumanEnemyData[]
                                    {
                                        new GoblinEnemyData(0,0),
                                        new GoblinEnemyData(1,0),
                                        new GoblinEnemyData(2,0),
                                    };
                                }
                            }
                            else
                            {

                                // fix, from 1 to 3
                                //En los pisos 1-3: deberían salir entre 1 y 3 enemigos.
                                //Pisos 4 - 6: 2 - 4 Enemigos
                                //Piso 7: 3 - 4 enemigos
                                var randomRooms = 1;
                                if (floorIndex <= 3)
                                {
                                    randomRooms = random.Next(1, 3);
                                }
                                else if (floorIndex <= 6)
                                {
                                    randomRooms = random.Next(2, 4);
                                }
                                else if (floorIndex >= 7)
                                {
                                    randomRooms = random.Next(3, 4);
                                }

                                enemies = new NonHumanEnemyData[randomRooms];
                                //OrcEncounters
                                int orcProbability = random.Next(0, 10);

                                if (orcProbability >= 8)
                                {
                                    enemies = new NonHumanEnemyData[1];
                                    enemies[0] = new OrcEnemyData(0,towerIndex);
                                }
                                else
                                {
                                    //Mix Encounters
                                    for (int i = 0; i < randomRooms; i++)
                                    {
                                        var index = random.Next(0, towerLayout.EnemiesRaces.Length - 1);
                                        var race = towerLayout.EnemiesRaces[index];

                                        var weakness = _db.GetEnemyWeakness(race);

                                        // TODO: Remove this 'if', and get the enemyData from another method
                                        if (race == EnemyRaceType.Goblin)
                                        {
                                            enemies[i] = new GoblinEnemyData(i,towerIndex);
                                        }
                                        else if (race == EnemyRaceType.GoblinArcher)
                                        {
                                            enemies[i] = new GoblinArcherEnemyData(i,towerIndex);
                                        }
                                        else if (race == EnemyRaceType.Orc)
                                        {
                                            enemies[i] = new OrcEnemyData(i,towerIndex);
                                        }
                                    }
                                }
                            }
                            // Register the initial bet when the room is generated
                            rundata.Bet = new()
                            {
                                InitialBet = enemies.Sum(x => x.GetDiceAndThresholdBaseCount())
                            };

                            // Register the starting coins quantity that the player has when enter to the room
                            rundata.TotalCoins -= rundata.Bet.InitialBet;
                            _db.WriteCurrency(CurrencyType.CO, rundata.TotalCoins);

                            // Save the difference of the current coins and the initial bet
                            room = new CombatRoomData()
                            {
                                Enemies = enemies
                            };

                            _db.WriteCurrentEnemiesInCombat(enemies);
                        }
                        break;
                    case RoomType.Treasure:
                        room = new TreasureRoomData()
                        {
                            // Prizes might depend of the tower.

                        };
                        break;
                    case RoomType.NPC:
                        room = MakeNPCRoomData();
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
                            var weakness = _db.GetEnemyWeakness(EnemyRaceType.Goblin/*Rat*/);

                            // TODO: remove this if.
                            if (towerLayout.Boss == EnemyRaceType.WarlockBoss)
                            {
                                var compType = random.Next(0, 2) == 0 ? ComparisonType.Even : ComparisonType.Odd;

                                var orcBoss = new WarlockBossEnemyData() { CompType = compType };
                                orcBoss.TurnsLeftToChangeCompType--;

                                if (_db.GetIsFTUE())
                                {
                                    orcBoss.Life = 4;
                                    orcBoss._startingLife = 4;
                                    //orcBoss._onDoubleBetDiceValueAdd = 0;
                                }
                                else
                                {
                                    orcBoss.Life = 15;
                                    orcBoss._startingLife = 15;
                                }

                                room = new WarlockBossRoomData()
                                {
                                    Boss = orcBoss,
                                    CompanionsData = new NonHumanEnemyData[]
                                    {
                                        new GoblinEnemyData(1,towerIndex) {  Weakness = weakness },
                                        new GoblinEnemyData(2,towerIndex) {  Weakness = weakness },
                                    },
                                };

                                _db.WriteCurrentEnemiesInCombat(new EnemyBaseData[] { (room as WarlockBossRoomData).Boss });
                            }

                            // Register the starting coins quantity that the player has when enter to the room
                            rundata.RoomStartingCoins = currency[CurrencyType.CO];

                            // Register the initial bet when the room is generated
                            rundata.Bet = new()
                            {
                                InitialBet = 4,
                            };

                            // Register the starting coins quantity that the player has when enter to the room
                            rundata.TotalCoins -= rundata.Bet.InitialBet;
                            _db.WriteCurrency(CurrencyType.CO, rundata.TotalCoins);
                        }
                        break;
                    case RoomType.PVP:
                        // The PVP doesn't consume the currency of the initial bet, because the bet is comnsumed when the player
                        // decides to fight or its steal intention is discovered
                        // Register the initial bet when the room is generated
                        rundata.Bet = new()
                        {
                            InitialBet = 3
                        };

                        var pvpRoom = (PVPRoomData)(room = new PVPRoomData());
                        pvpRoom.NemesisData = _db.FindPVPEnemyData(pvpRoom.StartingDiceCount);
                        _db.WriteCurrentEnemiesInCombat(new EnemyBaseData[] { pvpRoom.NemesisData });

                        break;
                }

                #region Enemies show values at start. This implementation is used because enemies required to show their at the begginning of the room.
                // Check if the room is a combat room, and if it is, update the equipment of the enemies
                if (room is CombatBaseData)
                {
                    var combatBaseRoom = room as CombatBaseData;
                    var enemies = UpdateEnemyEquipment(room as CombatBaseData);

                    foreach (var enemy in enemies)
                    {
                        var dieEnemy = enemy as IDiceEnemyData;

                        // If the player is in FTUE, do directly modifications to dice values
                        if (_db.GetIsFTUE())
                        {
                            // If the player is in the first floor and the room is of Combat, set the dice values to 7
                            enemies
                                ?.SelectMany(x => (x as IDiceEnemyData).BaseEquipments)
                                ?.ToList()
                                ?.ForEach(x =>
                                {
                                    var dummyValue = new Random().Next(1, 3);

                                    for (var i = 0; i < x.Dices.Length; i++)
                                    {
                                        x.Dices[i].DieValue = dummyValue;
                                    }

                                    x.CurrentValue = dummyValue;
                                    x.SelectedFaceIndex = 0;
                                });

                            if (room is CombatRoomData && floorIndex == 0)
                            {
                                enemies
                                ?.SelectMany(x => (x as IDiceEnemyData).EquipmentsToUse)
                                ?.ToList()
                                ?.ForEach(x =>
                                {
                                    var dummyValue = 7;

                                    for (var i = 0; i < x.Dices.Length; i++)
                                    {
                                        x.Dices[i].DieValue = dummyValue;
                                    }

                                    x.CurrentValue = dummyValue;
                                    x.SelectedFaceIndex = 0;
                                });
                            }
                            else
                            { 
                                enemies = UpdateEnemyEquipment(room as CombatBaseData);
                            }

                        }

                        combatBaseRoom.RegisterEnemyDieInfo(
                            enemy,
                            dieEnemy.EquipmentsToUse?.Select(x => new Equipment3D()
                            {
                                EntityDiceType = EntityDiceType.Enemy,
                                Faces = x.Dices,
                                RandomFacePosition = x.SelectedFaceIndex,
                                FaceValue = x.Dices[x.SelectedFaceIndex],
                                EquipmentType = x.EquipmentType,
                                Effect = x.Effect
                            }).ToArray());
                    }

                    _db.WriteCurrentEnemiesInCombat(enemies);
                }
                #endregion Enemies show values at start.

                rooms[floorIndex][roomIndex] = room;

                _db.WriteRoomsData(rooms);

            }

            //TODO: ---- Remove this, life should not be restarted!---------------
            rundata.Life = 20;
            //-------------------------
            rundata.RoomStartingLife = rundata.Life;

            // Register the currency change to the acumulated currency moves
            RegisterCurrencyChange(rundata, rundata.TotalCoins - rundata.RoomStartingCoins);

            _db.WriteFloorInfo(floorIndex, roomIndex);
            _db.WritePlayerRunData(rundata);

            response.Room = room;
            response.Success = ErrorCode.Success;

            return response;
        }

        public S2C_RunSummary SendEndRun()
        {
            var runData = _db.GetPlayerRunData();
            var currency = _db.GetCurrency();
            runData.OutComeType = runData.IsRunWin ? OutcomeType.Win : OutcomeType.Loss;

            var runResult = new RunResult()
            {
                ActivityResultType = runData.IsRunWin ? ActivityResultType.PlayerVictory : ActivityResultType.PlayerLose,
                TotalEnemiesBeaten = runData.TotalEnemiesBeaten,
                Rewards = runData.RewardsObtained.ToArray(),
                TotalCoins = currency[CurrencyType.CO],
                TowerInfo = _db.GetCurrentTowerInfo(),
            };

            var response = new S2C_RunSummary()
            {
                Result = runResult,

                Success = ErrorCode.Success,
            };

            var playerData = _db.GetPlayerData();

            // Register the current equipment to use it in the next run
            playerData.Equipment = runData.Equipment;

            _db.WritePlayerData(playerData);
            _db.WritePlayerRunData(runData);

            // restart
            _db.RestartRunData();

            return response;
        }

        public S2C_ReqDoubleBet SendDoublingBetResult(C2S_ReqDoubleBet msg)
        {
            var runData = _db.GetPlayerRunData();
            // Check if the runData or its Bet field have values before use them
            if (runData is not null and { Bet: not null })
            {
                EnemyBaseData[] enemies = null;

                // Register to the RunPlayerData if the bet was doubled or not
                runData.Bet.IsBetDoubled = msg.IsBetDoubled;

                if (runData.Bet.IsBetDoubled)
                {
                    var roomData = _db.GetCurrentRoomData();

                    switch (roomData)
                    {
                        case CombatRoomData combatRoomData:
                            if (combatRoomData.Enemies.Length == 1 && combatRoomData.Enemies[0].Race == EnemyRaceType.Orc)
                            {
                                enemies = new EnemyBaseData[] { combatRoomData.Enemies[0], new GoblinEnemyData(1,0), new GoblinEnemyData(2,0) };
                                combatRoomData.Enemies = new NonHumanEnemyData[] { combatRoomData.Enemies[0], new GoblinEnemyData(1,0), new GoblinEnemyData(2,0) };
                                _db.WriteCurrentEnemiesInCombat(enemies);
                            }
                            else
                            {
                                enemies = combatRoomData.Enemies;
                            }
                            Array.ForEach(enemies, x => x.OnDoubleBet());
                            break;

                        case PVPRoomData pvpRoomData:
                            enemies = new EnemyBaseData[] { pvpRoomData.NemesisData };
                            pvpRoomData.NemesisData.OnDoubleBet();
                            break;
                        case WarlockBossRoomData warlockRoomData:
                            enemies = new EnemyBaseData[] { warlockRoomData.Boss, new GoblinEnemyData(1,0), new GoblinEnemyData(2,0) };
                            warlockRoomData.Boss.OnDoubleBet();
                            break;
                    }

                    // Update the equipment of the enemies without change the current equipment (only add the bet values)s
                    enemies = UpdateEnemyEquipment(roomData as CombatBaseData, true);

                    #region Enemies show values at Doubled bet. This implementation is used because enemies required to show their at the doubling bet.
                    // Check if the room is a combat room, and if it is, update the equipment of the enemies
                    if (roomData is CombatBaseData)
                    {
                        var combatBaseRoom = roomData as CombatBaseData;
                        combatBaseRoom.ClearEnemyDiceInfo();

                        foreach (var enemy in enemies)
                        {
                            var dieEnemy = enemy as IDiceEnemyData;
                            combatBaseRoom.RegisterEnemyDieInfo(
                                enemy,
                                dieEnemy.EquipmentsToUse?.Select(x => new Equipment3D()
                                {
                                    EntityDiceType = EntityDiceType.Enemy,
                                    Faces = x.Dices,
                                    RandomFacePosition = x.SelectedFaceIndex,
                                    FaceValue = new Die()
                                    {
                                        DieValue = x.CurrentValue,
                                        IsCritic = x.Dices[x.SelectedFaceIndex].IsCritic,
                                    },
                                    EquipmentType = x.EquipmentType,
                                    Effect = x.Effect
                                }).ToArray());
                        }

                        _db.WriteCurrentEnemiesInCombat(enemies);
                    }
                    #endregion Enemies show values at Doubled bet.


                    _db.WriteCurrentRoomData(roomData);

                    var currency = _db.GetCurrency();

                    // Less the same initial quantity instead the doubled coin value
                    var coinsAmount = currency[CurrencyType.CO] - runData.Bet.InitialBet;
                    runData.TotalCoins = coinsAmount;

                    // Register the currency change to the acumulated currency moves
                    RegisterCurrencyChange(runData, -runData.Bet.InitialBet);

                    _db.WriteCurrency(CurrencyType.CO, coinsAmount);
                }
                _db.WritePlayerRunData(runData);

                return new S2C_ReqDoubleBet()
                {
                    Bet = runData.Bet,
                    Enemies = enemies,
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
            response.EnemiesDiceAntThreshold = SetEnemiesDiceAndThreshold();

            // If the player is dead, stop the iterations and return the data collected
            if (runData.Life > 0)
            {
                for (int i = 0; i < msg.Pairs.Length; i++)
                {
                    var pair = msg.Pairs[i];
                    EnemyBaseData enemyData = null;

                    // If the pair is null, ommit it because the player or the enmy are already defeated
                    if (pair is null)
                    {
                        continue;
                    }

                    // Get the enemy data depending on the room type
                    if (currentRoom is CombatRoomData)
                    {
                        enemyData = (currentRoom as CombatRoomData).Enemies.FirstOrDefault(x => x.IsAlive && x.EnemyIndex == pair.EnemyIndex);
                    }
                    else if (currentRoom is PVPRoomData)
                    {
                        enemyData = (currentRoom as PVPRoomData).NemesisData;
                    }
                    else if (currentRoom is BossRoomBaseData)
                    {
                        // TODO: Select the right enemy here!
                        var bossRoom = (currentRoom as BossRoomBaseData);
                        if (pair.EnemyIndex == 0)
                        {
                            enemyData = bossRoom.Boss;
                        }
                        else
                        {
                            enemyData = bossRoom.CompanionsData[pair.EnemyIndex - 1];
                        }
                    }

                    // If the enemy is dead, ommit him
                    if (!enemyData.IsAlive)
                    {
                        continue;
                    }

                    // Compare the values only if the characters still alive
                    var compare = GetCompareResult(currentRoom, pair);

                    if (compare != null)
                    {
                        response.Results[i] = compare;

                        if (compare.IsWin)
                        {
                            // Register the enemy comparative values and decrease the health
                            compare.EnemyLifePairing = new LifePairing()
                            {
                                StartingLife = enemyData.Life,
                                LifeOnCompare = compare.Difference,

                                // Try to decrease enemy life only if the enemy is not a nonhuman or if the nonhuman can receive damage
                                EndLife = enemyData.Life = compare is not PairCompareNonHumanResult || (compare as PairCompareNonHumanResult).CanEnemyReceiveDamage
                                    ? Math.Clamp(enemyData.Life - (compare.Difference > 0 ? compare.Difference : 1), 0, int.MaxValue)
                                    : enemyData.Life
                            };

                            // Check if the enemy is a nonhuman and if him has set the option to destroy the die
                            if (enemyData is NonHumanEnemyData)
                            {
                                var nonHumanData = (NonHumanEnemyData)enemyData;
                                if (nonHumanData.AreDiceAbleToBeDestroy)
                                {
                                    nonHumanData.DestroyDie();
                                }
                            }

                            // Try to kill the enemy (he couldn't still alive if the enemy required a special condition to be defeated)
                            if (enemyData.Life <= 0)
                            {
                                pair.IsSomeoneDead = true;
                                enemyData.TryToKillEnemy();
                            }

                            // Override the enemy data in each comparison
                            _db.WriteCurrentRoomData(currentRoom);
                        }
                        else
                        {
                            // If the enemy is a boss, increase the damage if is the case
                            //if (compare is PairCompareBossResult)
                            //{
                            //    compare.Difference += (compare as PairCompareBossResult).EnemyDamageIncreaseAmount;
                            //}

                            // Register the player comparative values and decrease the health
                            compare.PlayerLifePairing = new LifePairing();
                            {
                                compare.PlayerLifePairing.StartingLife = runData.Life;
                                compare.PlayerLifePairing.LifeOnCompare = compare.Difference;
                                compare.PlayerLifePairing.EndLife = runData.Life = Math.Clamp(runData.Life - compare.Difference, 0, 30);
                            };

                            // If the player is dead, set this into the response
                            if (runData.Life <= 0)
                            {
                                pair.IsSomeoneDead = true;
                            }
                        }
                    }
                    else
                    {
                        return new S2C_ReqPairsComparison(0) { Success = ErrorCode.Fail };
                    }
                }
            }
            response.PlayerLife = runData.Life;

            _db.WriteCurrentRoomData(currentRoom);
            _db.WritePlayerRunData(runData);

            response.Success = ErrorCode.Success;

            return response;
        }

        private PairCompareResult GetCompareResult(IRoomBaseData currentRoom, PairCompare pair)
        {
            var enemyDamageIncreaseAmount = 0;
            PairCompareResult result = null;

            switch (currentRoom)
            {
                case CombatRoomData combatRoom:
                    var enemy = combatRoom?.Enemies?.FirstOrDefault(x => x.IsAlive && x.EnemyIndex == pair.EnemyIndex);

                    // If the enemy is not null and is an IDiceEnemyData, get the value of the die that before was hidden
                    if (enemy is not null and IDiceEnemyData or IThresholdEnemyData)
                    {
                        pair.CompType = enemy is IDiceEnemyData ? ComparisonType.Die : ComparisonType.Threshold;
                        pair.EnemyDiceAndThresholdValue = (enemy as IDiceAndThresholdBaseEnemyData).GetDiceAndThresholdValue(pair.EnemyDiceAndThresholdIndex) ?? 0;
                    }
                    break;

                case PVPRoomData pvpRoom:
                    pair.CompType = ComparisonType.Die;
                    pair.EnemyDiceAndThresholdValue = pvpRoom.NemesisData.GetDiceAndThresholdValue(pair.EnemyDiceAndThresholdIndex) ?? 0;
                    break;

                case WarlockBossRoomData bossRoom:
                    var dieValue = bossRoom.Boss.GetDiceAndThresholdValue(pair.EnemyDiceAndThresholdIndex) ?? 0;
                    enemyDamageIncreaseAmount = bossRoom.Boss.DamageDiffIncreaseAmount;
                    if (pair.EnemyIndex == 0)
                    {
                        pair.EnemyDiceAndThresholdValue = dieValue;
                    }
                    break;
            }
            result = GetDiceAndThresholdComp(pair);

            // At the end, if the result is a PairCompareBossResult, set the enemy damage increase amount
            //if (result is PairCompareBossResult)
            //{
            //    (result as PairCompareBossResult).EnemyDamageIncreaseAmount = enemyDamageIncreaseAmount;
            //}

            return result;
        }

        private PairCompareResult GetDiceAndThresholdComp(PairCompare pair)
        {
            var playerDieTuple = _db.GetPlayerCurrentDices()[pair.PlayerDieIndex];
            var enemyData = _db.GetCurrentEnemiesInCombat()[pair.EnemyIndex];
            var playerDieEffect = playerDieTuple.effect;
            PairCompareResult pairCompareResult = null;

            // Create weakness variables but set them only if the enemy is a nonhuman
            var diff = pair.EnemyDiceAndThresholdValue - playerDieTuple.die.DieValue;

            //if (playerDieTuple.die.DieValue != pair.PlayerDieValue)
            //{
            //    throw new Exception("Fatal error, player dice is not the same!");
            //}

            // If the enemy is a nonhuman, get the weakness and check if the player die effect is the same
            if (enemyData is NonHumanEnemyData)
            {
                // If the enemy is th Warlock boss, create a boss result only if the comparison is even or odd
                if (enemyData is WarlockBossEnemyData && pair.CompType is ComparisonType.Even or ComparisonType.Odd)
                {
                    pairCompareResult = CreateWarlockBossPairingResult(playerDieTuple, pair);
                }
                else if (enemyData is OrcEnemyData)
                {
                    pairCompareResult = new PairCompareOrcResult();
                    diff += (pair as OrcPairCompare)?.SecondPlayerDieValue ?? 0;
                }
                else
                {
                    pairCompareResult = new PairCompareNonHumanResult();
                }

                var nonHumanEnemy = enemyData as NonHumanEnemyData;
                var nonHumanPairCompare = pairCompareResult as PairCompareNonHumanResult;
                var weakness = nonHumanEnemy.Weakness;

                // If the player die effect is the same as the weakness, set the advantage to 1
                nonHumanPairCompare.WeaknessAdvantage = weakness == playerDieEffect ? pair.PlayerElementMultiplier : 0;
                diff -= nonHumanPairCompare.WeaknessAdvantage;
            }

            // If any option was selected, create a normal result
            else
            {
                pairCompareResult = new();
            }

            // Set base values
            pairCompareResult.Difference = Math.Abs(diff);
            pairCompareResult.Result = (PairCompareResultType)Math.Sign(diff);
            pairCompareResult.PairCompare = pair;

            return pairCompareResult;
        }

        /// <summary>Function that creates a PairCompareBossResult for the Warlock boss</summary>
        /// <param name="playerDieTuple"></param>
        /// <param name="pair"></param>
        /// <returns></returns>
        private PairCompareBossResult CreateWarlockBossPairingResult((Die die, Effect effect) playerDieTuple, PairCompare pair)
        {
            var pairingResult = new PairCompareBossResult();
            pairingResult.CanEnemyReceiveDamage = pair.CompType == ComparisonType.Even
                ? (float)playerDieTuple.die.DieValue % 2 == 0
                : (float)playerDieTuple.die.DieValue % 2 != 0;

            return pairingResult;
        }

        private EnemyBaseData[] SetEnemiesDiceAndThreshold()
        {
            var currentRoom = _db.GetCurrentRoomData();
            var diceEnemies = new List<EnemyBaseData>();

            switch (currentRoom)
            {
                case CombatRoomData combatRoom:
                    diceEnemies.AddRange(combatRoom.Enemies?.Where(x => x.IsAlive)?.ToArray());
                    break;

                case PVPRoomData pvpRoom:
                    if (pvpRoom.NemesisData.IsAlive)
                    {
                        diceEnemies.Add(pvpRoom.NemesisData);
                    }
                    break;
                case BossRoomBaseData bossRoom:
                    if (bossRoom.Boss.IsAlive)
                    {
                        diceEnemies.Add(bossRoom.Boss);

                        if (bossRoom.CompanionsData != null && bossRoom.CompanionsData.Length > 0 && bossRoom.Boss.CompanionsInvoked > 0)
                        {
                            diceEnemies.AddRange(bossRoom.CompanionsData?.Where(x => x.IsAlive)?.ToArray());
                        }
                    }
                    break;
            }

            #region No-intuition implementation. This implementation is used because intuition is not implemented yet.
            // TODO: commented until intuition is implemented
            // If there are enemies that use dice, reveal their values
            //if (diceEnemies is not null && diceEnemies.Any(x => x is IDiceEnemyData))
            //{
            //    foreach (var item in diceEnemies.Select(x => x as IDiceEnemyData))
            //    {
            //        item?.OnRevealDice();
            //    }
            //}
            #endregion No-intuition implementation.

            _db.WriteCurrentRoomData(currentRoom);

            return diceEnemies.ToArray();
        }

        //public S2C_ReqRewards SendRewards(C2S_ReqRewards msg)
        //{
        //    var response = new S2C_ReqRewards();

        //    for (int i = 0; i < msg.RewardsInfo.Length; i++)
        //    {
        //        // fix this.
        //        response.Rewards.Add(msg.RewardsInfo[i]);
        //    }


        //    response.Success = ErrorCode.Success;

        //    return response;
        //}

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

            var currentRoomData = _db.GetCurrentRoomData() as CombatRoomData;
            var currencyData = _db.GetCurrency();

            var earnedCoins = 0;
            var rewards = default(RewardInfo[]);

            // Check if the player still alive and if the enemies are defeated
            var PlayerActivityResult = ActivityResultType.InProccess;
            if (playerRunData.Life > 0)
            {
                if (!currentRoomData.Enemies.Any(x => x.IsAlive))
                {
                    PlayerActivityResult = ActivityResultType.PlayerVictory;
                }
            }
            else
            {
                PlayerActivityResult = ActivityResultType.PlayerLose;
                playerRunData.OutCome = Outcome.OutOfLives;
            }

            // If the result still in progress, return only the status and register it
            if (PlayerActivityResult is ActivityResultType.InProccess)
            {
                response.Success = ErrorCode.Success;
                response.ResultInfo = new CombatRoomResult()
                {
                    ActivityResultType = PlayerActivityResult,
                    CoinsSpent = 1,
                };
                _db.WritePlayerRunData(playerRunData);
                return response;
            }

            // If the player still alive, recover the bet coins and get the same quantity (if the bet was not doubled) or
            // a random reward according (if the bet was doubled)
            if (PlayerActivityResult is ActivityResultType.PlayerVictory)
            {
                // If the player is in FTUE, get a random equipment reward
                if (_db.GetIsFTUE())
                {
                    var floorIndex = _db.GetCurrentFloorInfo().FloorIndex;

                    // If the player is in the first floor, get a random equipment reward
                    if (currentRoomData is CombatRoomData && (floorIndex == 0 || floorIndex == 1))
                    { 
                        // Recover the bet coins and get the same quantity too
                        earnedCoins = playerRunData.Bet.GetBet * 2;
                        rewards = new RewardInfo[]
                        {
                            new CurrencyReward()
                            {
                                Type = CurrencyType.CO,
                                Amount = earnedCoins
                            }
                        };
                    }
                    else if (currentRoomData is CombatRoomData && floorIndex == 3)
                    {
                        var randomReward = GetSpecificEquipmentReward(EquipmentType.Sword, 2);
                        rewards = new RewardInfo[] { randomReward };

                        // Recover the bet coins
                        earnedCoins = playerRunData.Bet.GetBet;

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
                                equipment.WasUnlockedRecently = !_db.GetEquipmentsData()[equipment.Type]
                                    ?.Any(x => x.EquipmentType == equipment.Type && x.EquipValue.Equals(equipment.Value)) 
                                    ?? true;

                                if (equipment.WasUnlockedRecently)
                                { 
                                    UnityEngine.Debug.Log("Unlocks equipment!");
                                }
                                _db.WriteUnlockedEquipment(equipment.Type, equipment.Value);
                            }
                            playerRunData.RewardsObtained.Add(randomReward);
                        }
                    }
                    else
                    {
                        // Recover the bet coins and get the same quantity too
                        earnedCoins = playerRunData.Bet.GetBet * 2;
                        rewards = new RewardInfo[]
                        {
                            new CurrencyReward()
                            {
                                Type = CurrencyType.CO,
                                Amount = earnedCoins
                            }
                        };
                        playerRunData.RewardsObtained.AddRange(rewards);
                    }
                }

                // Get back the bet coins and add the earned ones
                currencyData[CurrencyType.CO] += earnedCoins;
                playerRunData.TotalCoins = currencyData[CurrencyType.CO];

                // Register the currency change to the acumulated currency moves
                RegisterCurrencyChange(playerRunData, earnedCoins);

                // Save every currency modification
                _db.WriteCurrency(CurrencyType.CO, currencyData[CurrencyType.CO]);
            }

            // Get the enenmy defeat count according the Combat mode
            var defeatedEnemies = 0;
            var data = _db.GetCurrentRoomData();
            switch (data)
            {
                case CombatRoomData combatRoom:
                    defeatedEnemies = combatRoom.Enemies.Length;
                    break;

                case PVPRoomData pvpRoom:
                    defeatedEnemies = 1;
                    break;
            }
            playerRunData.TotalEnemiesBeaten += defeatedEnemies;

            response.ResultInfo = new CombatRoomResult()
            {
                ActivityResultType = PlayerActivityResult,
                TotalCoins = currencyData[CurrencyType.CO],
                EnemiesBeaten = defeatedEnemies,
                CoinsObtained = earnedCoins - playerRunData.Bet.GetBet, // Get the real coins obtened without consider the bet
                LostCoins = -playerRunData.Bet.GetBet, // The quantity of lost coins is the bet in negative
                TotalLife = playerRunData.Life,
                RoomStartingLife = playerRunData.RoomStartingLife,
                RoomStartingCoins = playerRunData.RoomStartingCoins,
                Bet = playerRunData.Bet,
                Rewards = rewards,
                Enemies = _db.GetCurrentEnemiesInCombat().ToArray()
            };

            response.Success = ErrorCode.Success;

            _db.WritePlayerRunData(playerRunData);

            return response;
        }

        [Obsolete("This function couldn't be used by frontend")]
        public S2C_ResponseBase SendAddCurrency(C2S_ReqAddCurrency msg)
        {
            var currencies = _db.GetCurrency();

            _db.WriteCurrency(msg.Type, currencies[msg.Type] + msg.Amount);

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public S2C_ReqRandomReward SendRandomReward(C2S_ReqRandomReward msg)
        {
            return new S2C_ReqRandomReward()
            {
                Reward = GetRandomReward(msg.Type, msg.Amount),
                Success = ErrorCode.Success
            };
        }

        private RewardInfo GetRandomReward(RewardType rewardType = RewardType.None, int amount = 4)
        {
            var random = new Random();


            var types = Enum.GetValues(typeof(RewardType));


            if (rewardType == RewardType.None)
            {
                rewardType = (RewardType)types.GetValue(random.Next(1, types.Length));
            }

            var reward = default(RewardInfo);

            if (rewardType == RewardType.Equipment)
            {
                var equipments = _db.GetUnlockableEquipments().ToList();

                var playerEquipment = _db.GetPlayerData().Equipment.GetAllEquipment();

                for (int i = 0; i < playerEquipment.Length; i++)
                {
                    var type = playerEquipment[i].Key;
                    var value = playerEquipment[i].Value;

                    var index = equipments.FindIndex(x => (int)x.EquipValue == (int)value && type == x.EquipmentType);

                    if (index >= 0)
                    {
                        equipments.RemoveAt(index);
                    }
                }

                var equipment = equipments[random.Next(0, equipments.Count)];

                reward = new EquipmentReward()
                {
                    Type = equipment.EquipmentType,
                    Value = equipment.EquipValue,
                    Level = equipment.Level,
                    Name = equipment.EquipValue
                };

                _db.WriteUnlockedEquipment(equipment.EquipmentType, equipment.EquipValue);

                equipments = _db.GetUnlockableEquipments();

                UnityEngine.Debug.Log("Locked equipments: " + equipments.Count);
            }
            else if (rewardType == RewardType.Currency)
            {
                var length = Enum.GetValues(typeof(CurrencyType)).Length;

                // for now let it be, coins
                var type = CurrencyType.CO; //(CurrencyType)random.Next(1, length);

                reward = new CurrencyReward() { Type = type, Amount = amount };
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

        public S2C_ReqUpgradeEquipment SendUpgradeEquipment(C2S_EquipmentValue msg)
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
                
                var playerRunData = _db.GetPlayerRunData();
                playerRunData.TotalCoins = currentAmount;             
                _db.WritePlayerRunData(playerRunData);
            }

            for (int i = 0; i < cost.Resources.Count; i++)
            {
                // TODO: decrease player resources.
            }

            var equipmentReference = _db.GetEquipmentsData()[msg.Type]
                ?.FirstOrDefault(x => x.EquipValue.EnumValue == msg.EquipValue);

            var initialLevel = equipmentReference?.Level ?? 0;
            var currentLevel = initialLevel;

            if (canUpgrade)
            {
                _db.WriteUpgradeEquipment(msg.Type, msg.EquipValue);
                currentLevel = equipmentReference?.Level ?? initialLevel;
            }

            return new S2C_ReqUpgradeEquipment() 
            { 
                Success = ErrorCode.Success,
                InitialLevel = initialLevel,
                CurrenLevel = currentLevel,
                Cost = cost
            };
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

            List<Equipment> orderedPlayerEquipments = new List<Equipment>();
            orderedPlayerEquipments.Clear();
            orderedPlayerEquipments.Add(currentEquipment);

            for (int i = 0; i < allPlayerEquipment.Length; i++)
            {
                var equipment = equipmentsDB[allPlayerEquipment[i].Key][allPlayerEquipment[i].Value];

                if (equipment != currentEquipment)
                {
                    orderedPlayerEquipments.Add(equipmentsDB[allPlayerEquipment[i].Key][allPlayerEquipment[i].Value]);
                }
            }

            //EquipmentDBRoulette
            //var equipmentDBRoulette = _db.GetRouletteData();
            var equipmentReward = equipmentsDB[msg.Type][msg.EquipValue];//equipmentDBRoulette[msg.EquipValue];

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
                CurrentEquipment = currentEquipment,
                CurrentPlayerEquipment = orderedPlayerEquipments,

                Success = ErrorCode.Success
            };

            return response;
        }

        public S2C_ResponseBase SendPVPPlayerDecision(C2S_ReqPVPPlayerDecision msg)
        {
            var pvpRoomData = _db.GetCurrentRoomData() as PVPRoomData;
            pvpRoomData.PlayerDecision = msg.Decision;
            _db.WriteCurrentRoomData(pvpRoomData);

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public S2C_ResponseBase SendOrcBossRoomCompType(C2S_ReqOrcBossCompTypeChange msg)
        {
            var bossRoom = _db.GetCurrentRoomData() as WarlockBossRoomData;
            var bossData = (bossRoom.Boss as WarlockBossEnemyData);

            if (msg.IsForceChange)
            {
                bossData.CompType = msg.ForcedCompType;
                bossData.TurnsLeftToChangeCompType = 2;
            }
            else
            {
                if (bossData.TurnsLeftToChangeCompType == 0)
                {
                    bossData.CompType = bossData.CompType == ComparisonType.Even ? ComparisonType.Odd : ComparisonType.Even;

                    bossData.TurnsLeftToChangeCompType = 2;
                }
            }

            bossData.TurnsLeftToChangeCompType--;

            _db.WriteCurrentRoomData(bossRoom);

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public S2C_ReqDoubleBet SendPVPDoublingBetResult(C2S_ReqDoubleBet msg)
        {
            var rundata = _db.GetPlayerRunData();
            var currency = _db.GetCurrency();

            // Save the difference of the current coins and the initial bet
            var coinsAmount = currency[CurrencyType.CO] - rundata.Bet.InitialBet;
            _db.WriteCurrency(CurrencyType.CO, coinsAmount);
            rundata.TotalCoins = currency[CurrencyType.CO];

            // Register the currency change to the acumulated currency moves
            RegisterCurrencyChange(rundata, -rundata.Bet.InitialBet);
            _db.WritePlayerRunData(rundata);

            return SendDoublingBetResult(msg);
        }

        public S2C_ReqPVPStealRollDie SendPVPStealRollDie()
        {
            var pvpRoomData = _db.GetCurrentRoomData() as PVPRoomData;
            var goldCurrency = _db.GetCurrency()[CurrencyType.CO];

            // Check if tha player already rolled the die and return the result stored in the room data
            if (pvpRoomData is not null and { PlayerDecision: not null } and { StealResultType: not null })
            {
                return new S2C_ReqPVPStealRollDie()
                {
                    Success = ErrorCode.Success,
                    DieValue = pvpRoomData.StealResultValue ?? 1,
                    AmountStolen = 3,
                    StealResultType = pvpRoomData.StealResultType ?? PVPStealResultType.FailAndFight
                };
            }

            var random = new Random();
            var randomValue = 0;

            if (_db.GetIsFTUE() && !_db.GetIsGameEventRaisedBefore(GameEvent.OnEnterPVPRoom))
            {
                randomValue = 2;
                _db.WriteGameEventRaisedBefore(GameEvent.OnEnterPVPRoom);
            }
            else
            {
                randomValue = random.Next(1, 7);
            }

            var response = new S2C_ReqPVPStealRollDie()
            {
                Success = ErrorCode.Success,
                DieValue = randomValue,
                AmountStolen = 3,
                NemesisData = pvpRoomData.NemesisData,
                StealResultType = randomValue switch
                {
                    5 or 6 => PVPStealResultType.NemesisStolen,
                    3 or 4 => PVPStealResultType.FailAndScape,
                    1 or 2 => PVPStealResultType.FailAndFight,
                    _ => PVPStealResultType.None,
                }
            };

            pvpRoomData.StealResultType = response.StealResultType;
            pvpRoomData.StealResultValue = response.DieValue;

            // Only if the player fail to steal, modifiy the initial bet and register it
            if (response.StealResultType is PVPStealResultType.FailAndFight)
            {
                // Steal Three coins to the nemesis
                response.RunData = _db.GetPlayerRunData();
                response.RunData.Bet = new Bet()
                {
                    InitialBet = 5
                };
                _db.WriteCurrency(CurrencyType.CO, goldCurrency - response.RunData.Bet.InitialBet);
                response.RunData.TotalCoins = _db.GetCurrency()[CurrencyType.CO];

                // Register the currency change to the acumulated currency moves
                RegisterCurrencyChange(response.RunData, -response.RunData.Bet.InitialBet);

                foreach (var equipment in pvpRoomData.NemesisData.BaseEquipments)
                {
                    // Minus one to each dice value of the nemesis
                    var newDice = equipment.Dices.ToList();
                    newDice.ForEach(x => x.DieValue -= 1);

                    equipment.Dices = newDice.ToArray();
                }
                _db.WritePlayerRunData(response.RunData);
            }

            _db.WriteCurrentRoomData(pvpRoomData);
            return response;
        }

        public S2C_ReqRoomResult SendPVPCombatRoomResult()
        {
            var response = new S2C_ReqRoomResult();
            var rewards = default(RewardInfo[]);

            var playerRunData = _db.GetPlayerRunData();
            var goldCurrencyData = _db.GetCurrency()[CurrencyType.CO];
            var pvpRoomData = _db.GetCurrentRoomData() as PVPRoomData;

            var PlayerActivityResult = ActivityResultType.None;
            response.Success = ErrorCode.Success;

            // Check if the player still alive and if the enemies are defeated
            if (playerRunData.Life > 0)
            {
                // If the player decided to steal and if the nemesis was stolen, check if the player is not in trouble
                if (pvpRoomData.PlayerDecision is PVPPlayerDecision.Steal)
                {
                    PlayerActivityResult =
                        // If the player selected steal to nemesis and the nemesis was stolen (or the player excape), the player won
                        (pvpRoomData.StealResultType is PVPStealResultType.NemesisStolen or PVPStealResultType.FailAndScape) ||

                        // If the player selected fight and the nemesis was defeated, the player won
                        (pvpRoomData.StealResultType is PVPStealResultType.FailAndFight && !pvpRoomData.NemesisData.IsAlive)
                            ? ActivityResultType.PlayerVictory
                            : ActivityResultType.InProccess;
                }

                // Or if the player decided to fight and there aren't any enemy alive and the player still alive, the player won
                else if (pvpRoomData.PlayerDecision is PVPPlayerDecision.Fight)
                {
                    PlayerActivityResult = pvpRoomData.NemesisData.IsAlive ? ActivityResultType.InProccess : ActivityResultType.PlayerVictory;
                }
            }
            else
            {
                PlayerActivityResult = ActivityResultType.PlayerLose;
                playerRunData.OutCome = Outcome.OutOfLives;
            }

            // If the result still in progress, return only the status and register it
            if (PlayerActivityResult is ActivityResultType.InProccess)
            {
                response.ResultInfo = new PVPRoomResult()
                {
                    ActivityResultType = PlayerActivityResult
                };
                _db.WritePlayerRunData(playerRunData);
                return response;
            }
            else
            {
                // If the player decided to fight at the begining and the nemesis was defeated, the player won the currency bet and the player don't escape
                if (PlayerActivityResult is ActivityResultType.PlayerVictory)
                {
                    var earnedCoins = 0;

                    if (pvpRoomData.PlayerDecision is PVPPlayerDecision.Fight)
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
                            rewards = new RewardInfo[]
                            {
                                new CurrencyReward()
                                {
                                    Type = CurrencyType.CO,
                                    Amount = earnedCoins
                                }
                            };
                            playerRunData.RewardsObtained.AddRange(rewards);
                        }

                        // Get back the bet coins and add the earned ones
                        goldCurrencyData += earnedCoins;
                    }
                    else if (pvpRoomData.PlayerDecision is PVPPlayerDecision.Steal && pvpRoomData.StealResultType is not PVPStealResultType.FailAndScape)
                    {
                        // If the player accepts the fight at start, the bet is double (recover the initial bet and win the same amount)
                        if (_db.GetIsFTUE())
                        {
                            earnedCoins = playerRunData.Bet.GetBet * 2;
                            goldCurrencyData += earnedCoins;
                            rewards = new RewardInfo[]
                            {
                                new CurrencyReward()
                                {
                                    Type = CurrencyType.CO,
                                    Amount = earnedCoins
                                }
                            };

                            playerRunData.RewardsObtained.AddRange(rewards);
                        }
                        else
                        {
                            earnedCoins = playerRunData.Bet.GetBet * 2;
                            goldCurrencyData += earnedCoins;
                            rewards = new RewardInfo[]
                            {
                                new CurrencyReward()
                                {
                                    Type = CurrencyType.CO,
                                    Amount = earnedCoins
                                }
                            };

                            playerRunData.RewardsObtained.AddRange(rewards);
                        }
                    }

                    playerRunData.TotalCoins = goldCurrencyData;

                    // Register the currency change to the acumulated currency moves
                    RegisterCurrencyChange(playerRunData, earnedCoins);

                    _db.WriteCurrency(CurrencyType.CO, goldCurrencyData);
                }

                var enemyDefeated = PlayerActivityResult is ActivityResultType.PlayerVictory ? 1 : 0;
                playerRunData.TotalEnemiesBeaten += enemyDefeated;
                _db.WritePlayerRunData(playerRunData);

                response.ResultInfo = new PVPRoomResult()
                {
                    ActivityResultType = PlayerActivityResult,
                    TotalCoins = goldCurrencyData,
                    EnemiesBeaten = enemyDefeated,
                    CoinsObtained = playerRunData.TotalCoins - playerRunData.RoomStartingCoins, // Get the real coins obtened without consider the bet
                    LostCoins = -playerRunData.Bet.GetBet, // The quantity of lost coins is the bet in negative
                    TotalLife = playerRunData.Life,
                    RoomStartingLife = playerRunData.RoomStartingLife,
                    RoomStartingCoins = playerRunData.RoomStartingCoins,
                    Bet = playerRunData.Bet,
                    Rewards = rewards,
                    Enemies = _db.GetCurrentEnemiesInCombat()
                };
                return response;
            }
        }

        public S2C_ReqDoubleBet SendBossDoubleBetEquipment(C2S_ReqDoubleBet msg)
        {
            //var rundata = _db.GetPlayerRunData();
            //var currency = _db.GetCurrency();

            //// Save the difference of the current coins and the initial bet
            //var coinsAmount = currency[CurrencyType.CO] - rundata.Bet.InitialBet;
            //_db.WriteCurrency(CurrencyType.CO, coinsAmount);

            var inCombat = _db.GetCurrentEnemiesInCombat();
            var bossRoomCombat = _db.GetCurrentRoomData() as BossRoomBaseData;
            var newEnemies = inCombat.ToList();

            var bossEnemyData = inCombat?.FirstOrDefault(x => x is BossEnemyBaseData);
            if (bossEnemyData is not null)
            {
                newEnemies = new List<EnemyBaseData> { bossRoomCombat.Boss }.Concat(bossRoomCombat.CompanionsData)?.ToList();
            }

            _db.WriteCurrentEnemiesInCombat(newEnemies.ToArray());

            return SendDoublingBetResult(msg);
        }

        public S2C_ReqDoubleBet SendOrcDoubleBetEquipment(C2S_ReqDoubleBet msg)
        {
            var inCombat = _db.GetCurrentEnemiesInCombat();
            var newEnemies = inCombat.ToList();
            newEnemies.Add(new GoblinEnemyData(1,0));
            newEnemies.Add(new GoblinEnemyData(2,0));

            _db.WriteCurrentEnemiesInCombat(newEnemies.ToArray());
            return SendDoublingBetResult(msg);
        }

        private EquipmentReward GetRandomEquipmentReward()
        {
            var equipmentLength = Enum.GetValues(typeof(EquipmentType)).Length;

            var type = (EquipmentType)new Random().Next(0, equipmentLength);
            var equipValue = Utils.GetEquipmentEnum(type);
            var value = Utils.GetEquipmentValue(type, 1);
            var level = _db.GetEquipmentsData()[type][value].Level;

            return new EquipmentReward()
            {
                Type = type,
                Value = value,
                Level = level,
                Name = value
            };
        }

        private EquipmentReward GetSpecificEquipmentReward(EquipmentType equipmentType, int equipmentIndex)
        {
            var type = equipmentType;
            var equipValue = Utils.GetEquipmentEnum(type);
            var value = Utils.GetEquipmentValue(type, equipmentIndex);
            var level = _db.GetEquipmentsData()[type][value].Level;

            return new EquipmentReward()
            {
                Type = type,
                Value = value,
                Level = level,
                Name = value
            };
        }
        public S2C_ReqRoomResult SendBossRoomResult()
        {
            var response = new S2C_ReqRoomResult();
            var rewards = default(RewardInfo[]);

            var playerRunData = _db.GetPlayerRunData();
            var goldCurrencyData = _db.GetCurrency()[CurrencyType.CO];
            var bossRoomData = _db.GetCurrentRoomData() as BossRoomBaseData;

            var PlayerActivityResult = ActivityResultType.None;
            response.Success = ErrorCode.Success;

            // Check if the player still alive and if the enemies are defeated
            if (playerRunData.Life > 0)
            {
                PlayerActivityResult = bossRoomData.Boss.IsAlive ? ActivityResultType.InProccess : ActivityResultType.PlayerVictory;
            }
            else
            {
                PlayerActivityResult = ActivityResultType.PlayerLose;
                playerRunData.OutCome = Outcome.OutOfLives;
            }


            // If the result still in progress, return only the status and register it
            if (PlayerActivityResult is ActivityResultType.InProccess)
            {
                response.ResultInfo = new BossRoomResult()
                {
                    ActivityResultType = PlayerActivityResult,
                    Enemies = _db.GetCurrentEnemiesInCombat().ToArray()
                };

                _db.WritePlayerRunData(playerRunData);
                return response;
            }
            else
            {
                // If the player decided to fight at the begining and the nemesis was defeated, the player won the currency bet and the player don't escape
                if (PlayerActivityResult is ActivityResultType.PlayerVictory)
                {
                    playerRunData.IsRunWin = true;

                    var earnedCoins = 0;

                    // If the bet is doubled, get a reward between equipment or the same bet quantity
                    if (playerRunData.Bet.IsBetDoubled)
                    {
                        var randomReward = GetRandomReward(_db.GetIsFTUE() ? RewardType.Currency : RewardType.None);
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
                        rewards = new RewardInfo[]
                        {
                            new CurrencyReward()
                            {
                                Type = CurrencyType.CO,
                                Amount = earnedCoins
                            }
                        };
                        playerRunData.RewardsObtained.AddRange(rewards);
                    }

                    // Get back the bet coins and add the earned ones
                    goldCurrencyData += earnedCoins;

                    playerRunData.TotalCoins = goldCurrencyData;

                    // Register the currency change to the acumulated currency moves
                    RegisterCurrencyChange(playerRunData, earnedCoins);

                    // Save every currency modification
                    _db.WriteCurrency(CurrencyType.CO, goldCurrencyData);
                }

                var enemyDefeated = PlayerActivityResult is ActivityResultType.PlayerVictory ? 1 : 0;
                playerRunData.TotalEnemiesBeaten += enemyDefeated;

                _db.WriteFTUEValue(false);
                _db.WritePlayerRunData(playerRunData);

                response.ResultInfo = new BossRoomResult()
                {
                    ActivityResultType = PlayerActivityResult,
                    TotalCoins = goldCurrencyData,
                    EnemiesBeaten = enemyDefeated,
                    CoinsObtained = playerRunData.TotalCoins - playerRunData.RoomStartingCoins, // Get the real coins obtened without consider the bet
                    LostCoins = -playerRunData.Bet.GetBet, // The quantity of lost coins is the bet in negative
                    TotalLife = playerRunData.Life,
                    RoomStartingLife = playerRunData.RoomStartingLife,
                    RoomStartingCoins = playerRunData.RoomStartingCoins,
                    Bet = playerRunData.Bet,
                    Rewards = rewards
                };
                return response;
            }
        }

        // TODO: the wheel should be deterministic.
        public S2C_ReqTreasureWheelPieces SendTresureRoomPieces()
        {
            var totalPieces = 6; // min 2, max 12

            var pieces = new WheelPieceData[totalPieces];

            var response = new S2C_ReqTreasureWheelPieces()
            {
                Pieces = pieces,
                Success = ErrorCode.Success
            };

            var chance = 1f / pieces.Length;
            var random = new Random();

            var hasAnyEquipmentReward = false;
            var hasAnyCoinReward = false;

            for (int i = 0; i < totalPieces; i++)
            {
                var rewardType = (RewardType)random.Next(1, 3);

                AbstractEnum type = 0;
                AbstractEnum rewardValue = 0;
                var amount = 4;

                if (rewardType == RewardType.Currency)
                {
                    hasAnyCoinReward = true;

                    var currency = GetRandomCurrencyReward();
                    type = currency.Item1;
                    rewardValue = currency.Item2;
                    amount = currency.Item3;
                }
                else
                {
                    hasAnyEquipmentReward = true;

                    var reward = GetRandomEquipmentReward();

                    type = reward.Item1;
                    rewardValue = reward.Item2;
                }

                pieces[i] = new WheelPieceData()
                {
                    RewardType = rewardType,
                    RewardTypeInfo = type,
                    RewardValue = rewardValue,
                    Amount = amount,
                    Chance = chance
                };
            }

            if (!hasAnyCoinReward)
            {
                var currency = GetRandomCurrencyReward();

                pieces[random.Next(0, pieces.Length)] = new WheelPieceData()
                {
                    RewardType = RewardType.Currency,
                    RewardTypeInfo = currency.Item1,
                    RewardValue = currency.Item2,
                    Amount = currency.Item3,
                    Chance = chance
                };
            }
            else if (!hasAnyEquipmentReward)
            {
                var equipment = GetRandomEquipmentReward();

                pieces[random.Next(0, pieces.Length)] = new WheelPieceData()
                {
                    RewardType = RewardType.Equipment,
                    RewardTypeInfo = equipment.Item1,
                    RewardValue = equipment.Item2,
                    Amount = 1,
                    Chance = chance
                };
            }

            (AbstractEnum, AbstractEnum) GetRandomEquipmentReward()
            {
                var equipments = _db.GetAllUnlockableEquipmentNotEquiped();

                var equipment = equipments[random.Next(0, equipments.Count)];

                return (equipment.EquipmentType, equipment.EquipValue);
            }


            (AbstractEnum, AbstractEnum, int) GetRandomCurrencyReward()
            {
                hasAnyEquipmentReward = true;
                var type = CurrencyType.CO;
                var rewardValue = CurrencyType.CO;
                var amount = random.Next(1, 15);

                var abstractTypeEnum = (AbstractEnum)type;
                abstractTypeEnum.Name = "Coins";

                return (abstractTypeEnum, rewardValue, amount);
            }

            return response;
        }

        public void RegisterCurrencyChange(PlayerRunData playerRunData, int amount)
        {
            if (amount > 0)
            {
                playerRunData.TotalCoinsEarned += amount;
            }
            else if (amount < 0)
            {
                playerRunData.TotalCoinsSpend += Math.Abs(amount);
            }
        }
    }
}