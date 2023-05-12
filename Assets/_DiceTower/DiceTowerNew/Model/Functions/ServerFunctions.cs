using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public class ServerFunctions
    {

        // save this data in Playfab?
        #region This will be on playfab
        private Dictionary<EquipmentType, List<Equipment>> _equipmentDataBase_Test = new Dictionary<EquipmentType, List<Equipment>>()
        {
            { EquipmentType.Default, new List<Equipment>() { new Equipment()
             {
                EquipmentType = EquipmentType.Default,
                Status = Status.None,
                Dices =
                {
                    new Die() { DieValue = 1, IsCritic = false  },
                    new Die() { DieValue = 2, IsCritic = false  },
                    new Die() { DieValue = 3, IsCritic = false  },
                    new Die() { DieValue = 4, IsCritic = false  },
                    new Die() { DieValue = 5, IsCritic = false  },
                    new Die() { DieValue = 6, IsCritic = false  },
                },
            } } },
            { EquipmentType.PoisonusHelmet, new List<Equipment>() { new Equipment()
             {
                EquipmentType = EquipmentType.PoisonusHelmet,
                Status = Status.None,
                Dices =
                {
                    new Die() { DieValue = -1, IsCritic = false },
                    new Die() { DieValue = 2,  IsCritic = false },
                    new Die() { DieValue = 0,  IsCritic = false },
                    new Die() { DieValue = 4,  IsCritic = false },
                    new Die() { DieValue = -5, IsCritic = false },
                    new Die() { DieValue = 8,  IsCritic = false },
                },
            } } },
        };

        #endregion

        private readonly IDBHandler _db;

        public ServerFunctions(IDBHandler db)
        {
            _db = db;
        }

        public async Task<S2C_ReqDiceRoll> SendRollDices(C2S_ReqDiceRoll msg)
        {
            var diceResponse = new S2C_ReqDiceRoll();

            var random = new Random();

            // Randomizes the quipment order
            var runData = await _db.GetPlayerRunData();

            var equiments = runData.Equipment.GetAllEquipment().OrderBy(x => random.Next());
            var equipmentLevel = 0;

            for (int i = 0; i < msg.DiceCount; i++)
            {
                var item = equiments.ElementAt(i);

                var die = _equipmentDataBase_Test[item][equipmentLevel].Dices[random.Next(0, 6)];

                diceResponse.Dice.Add(die);
            }

            diceResponse.Set = GetHighestPossibleValidSet(diceResponse.Dice);
            diceResponse.Success = ErrorCode.Success;

            return diceResponse;
        }

        private SetType GetHighestPossibleValidSet(List<Die> dices)
        {
            // do the calculations for the possible set,

            return SetType.None;
        }

        public async Task<S2C_ReqTower> SendTower(C2S_ReqTower msg)
        {
            // TODO: the real behavior is: if the tower doesn't exist, generate one, if exist get that data from playfab and return it.
            var response = new S2C_ReqTower();

            var random = new Random();

            var floorsCount = random.Next(3, 7);

            var towerInfo = await _db.GetCurrentTowerInfo();

            if (towerInfo == null)
            {
                towerInfo = new TowerInfo();

                towerInfo.Floors = new TowerFloorInfo[floorsCount];

                for (int i = 0; i < towerInfo.Floors.Length; i++)
                {
                    // fix, from 1 to 3
                    var roomsCount = random.Next(0, 3);

                    // remove the "+1"
                    var count = roomsCount + 1;

                    var roomsTypes = new RoomType[count];


                    for (int j = 0; j < roomsCount; j++)
                    {
                        roomsTypes[j] = (RoomType)random.Next(0, 4);
                    }

                    // remove
                    roomsTypes[roomsTypes.Length - 1] = RoomType.Combat;

                    towerInfo.Floors[i] = new TowerFloorInfo() { RoomTypes = roomsTypes };
                }
            }

            // Map Configuration
            response.TowerInfo = towerInfo;

            await _db.WriteCurrentTowerInfo(towerInfo);
            var floorInfo = await _db.GetCurrentFloorInfo();

            response.FloorInfo = floorInfo;

            response.Success = ErrorCode.Success;

            return response;
        }

        public async Task<S2C_ReqTowerNextFloor> SendTowerNextFloor()
        {
            var res = new S2C_ReqTowerNextFloor();

            var floorInfo = await _db.GetCurrentFloorInfo();
            var towerInfo = await _db.GetCurrentTowerInfo();

            if (floorInfo.FloorIndex + 1 < towerInfo.Floors.Length)
            {
                floorInfo.FloorIndex++;
            }
            else
            {
                floorInfo.FloorIndex = 0;
                res.IsTowerComplete = true;
            }

            await _db.WriteFloorInfo(floorInfo.FloorIndex, floorInfo.RoomIndex);

            res.Success = ErrorCode.Success;

            res.FloorIndex = floorInfo.FloorIndex;

            return res;
        }

        public async Task<S2C_ResponseBase> SendRunLost()
        {
            await _db.WriteFloorInfo(0, 0);

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public async Task<S2C_ReqGeneratedRoom> SendGeneratedRoom(C2S_ReqGeneratedRoom msg)
        {
            var response = new S2C_ReqGeneratedRoom();

            var rooms = await _db.GetCurrentRooms();

            var rundata = await _db.GetPlayerRunData();

            var floorIndex = msg.FloorInfo.FloorIndex;
            var roomIndex = msg.FloorInfo.RoomIndex;

            IRoomBaseData room = null;

            if (rooms == null || rooms[msg.FloorInfo.FloorIndex][msg.FloorInfo.RoomIndex] != null) // Error
            {
                var towerInfo = await _db.GetCurrentTowerInfo();
                var roomType = towerInfo.Floors[msg.FloorInfo.FloorIndex].RoomTypes[msg.FloorInfo.RoomIndex];

                if (rooms == null)
                {
                    rooms = new IRoomBaseData[towerInfo.Floors.Length][];
                }

                rooms[floorIndex] = new IRoomBaseData[towerInfo.Floors[roomIndex].RoomTypes.Length];

                switch (roomType)
                {
                    case RoomType.Combat:

                        var randomRooms = UnityEngine.Random.Range(1, 5);
                        var enemyNumber = new List<EnemyRaceType>();

                        for (int i = 0; i < randomRooms; i++)
                        {
                            enemyNumber.Add(EnemyRaceType.Goblin);
                        }

                        rundata.TotalCoins -= enemyNumber.Count;

                        room = new CombatRoomData()
                        {
                            Enemies = enemyNumber
                            //{
                            //    EnemyRaceType.Goblin,
                            //    EnemyRaceType.Goblin,
                            //}
                        };
                        break;
                    case RoomType.Treasure:
                        room = new TreasureRoomData()
                        {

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
                        room = new BossRoomData()
                        {

                        };
                        break;
                }

                rooms[floorIndex][roomIndex] = room;
            }

            await _db.WritePlayerRunData(rundata);
            await _db.WriteRoomsData(rooms);

            response.Room = room;
            response.Success = ErrorCode.Success;

            return response;
        }

        public async Task<S2C_ReqPairsComparison> SendComparePair(C2S_ReqPairsComparison msg)
        {
            var response = new S2C_ReqPairsComparison(msg.Pairs.Length);

            var runData = await _db.GetPlayerRunData();

            for (int i = 0; i < msg.Pairs.Length; i++)
            {
                var pair = msg.Pairs[i];

                var compare = GetCompareResult(pair);

                if (compare != null)
                {
                    response.Results[i] = compare;

                    if (compare.IsWin)
                    {

                        // Remove enemy
                    }
                    else
                    {
                        runData.Life = Math.Clamp(runData.Life - compare.Difference, 0, 10);
                        // decrease player health with diff
                    }
                }
                else
                {
                    return new S2C_ReqPairsComparison(0) { Success = ErrorCode.Fail };
                }
            }

            await _db.WritePlayerRunData(runData);

            response.Success = ErrorCode.Success;

            return response;
        }

        private PairCompareResultBase GetCompareResult(PairCompare pair)
        {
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
            var diff = pair.EnemyValue - pair.PlayerValue;

            return new PairCompareThreshold()
            {
                Difference = Math.Abs(diff),
                Result = (PairCompareResultType)Math.Sign(diff),
                EnemyIndex = pair.EnemyIndex,
            };
        }

        public async Task<S2C_ReqRewards> SendRewards(C2S_ReqRewards msg)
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

        public async Task<S2C_PlayerRunData> SendPlayerRunData()
        {
            var response = new S2C_PlayerRunData()
            {
                RunData = await _db.GetPlayerRunData(),
                Success = ErrorCode.Success
            };

            return response;
        }

        public async Task<S2C_PlayerData> SendPlayerData(C2S_ReqPlayerData msg)
        {
            var response = new S2C_PlayerData()
            {
                Data = await _db.GetPlayerData(),
                Success = ErrorCode.Success
            };

            return response;
        }

        public async Task<S2C_ReqRoomResult> SendCombatRoomResult()
        {
            var response = new S2C_ReqRoomResult();

            var playerRunData = await _db.GetPlayerRunData();

            response.ResultInfo = new CombatRoomResult()
            {
                IsPlayerWin = playerRunData.Life > 0, // verify if player indeed won
                TotalCoins = playerRunData.TotalCoins,
                EnemiesBeaten = 0,
                CoinsObtained = 0,
                LostCoins = 0,
                TotalLife = 0,
                Rewards = { new RewardInfo() { Type = RewardType.Equipment, EnumValue = 0 } }
            };


            response.Success = ErrorCode.Success;

            return response;
        }

        public async Task<S2C_ResponseBase> SendTowerInfo()
        {
            return null;
        }
    }
}