using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceTowerNew
{
    public class ServerFunctions
    {

        // save this data in Playfab?
        #region This will be on playfab
        private static int _currentFloor_TEST;
        private static TowerFloorData[] _data_TEST;
        private static PlayerRunData _runData_TEST = new PlayerRunData();
        private static PlayerData _playerData_TEST = new PlayerData();
        private static (IRoomBaseData, RoomType)[][] _roomsData_TEST;
        private static Dictionary<EquipmentType, List<Equipment>> _equipmentDataBase_Test = new Dictionary<EquipmentType, List<Equipment>>()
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

        private DummyDB _dummyDB;

        public static S2C_ReqDiceRoll SendRollDices(C2S_ReqDiceRoll msg)
        {
            var diceResponse = new S2C_ReqDiceRoll();

            var random = new Random();

            // Randomizes the quipment order
            var equiments = _runData_TEST.Equipment.GetAllEquipment().OrderBy(x => random.Next());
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

        private static SetType GetHighestPossibleValidSet(List<Die> dices)
        {
            // do the calculations for the possible set,

            return SetType.None;
        }

        public static S2C_ReqTower SendTower(C2S_ReqTower msg)
        {
            // TODO: the real behavior is: if the tower doesn't exist, generate one, if exist get that data from playfab and return it.
            var response = new S2C_ReqTower();

            // TODO: get this from playfab
            _runData_TEST = new PlayerRunData()
            {
                Life = 10,
                TotalCoins = 12,
            };

            // Testing, this should have the playerData equipment
            _runData_TEST.Equipment.SetEquipment(BodyPart.Feets, EquipmentType.PoisonusHelmet, 0);
            _runData_TEST.Equipment.SetEquipment(BodyPart.Hands, EquipmentType.Default, 0);
            _runData_TEST.Equipment.SetEquipment(BodyPart.Head, EquipmentType.Default, 0);
            _runData_TEST.Equipment.SetEquipment(BodyPart.Hips, EquipmentType.Default, 0);
            _runData_TEST.Equipment.SetEquipment(BodyPart.Legs, EquipmentType.Default, 0);
            _runData_TEST.Equipment.SetEquipment(BodyPart.Shoulders, EquipmentType.Default, 0);

            var random = new Random();

            var floorsCount = random.Next(3, 7);
            var floors = new TowerFloorData[floorsCount];

            _roomsData_TEST = new (IRoomBaseData, RoomType)[floors.Length][];

            for (int i = 0; i < floors.Length; i++)
            {
                // fix, from 1 to 3
                var roomsCount = random.Next(0, 3);

                // remove the "+1"
                var count = roomsCount + 1;

                var roomsTypes = new RoomType[count];

                _roomsData_TEST[i] = new (IRoomBaseData, RoomType)[count];

                for (int j = 0; j < roomsCount; j++)
                {
                    roomsTypes[j] = (RoomType)random.Next(0, 4);

                    _roomsData_TEST[i][j] = (null, roomsTypes[j]);
                }

                // remove
                roomsTypes[roomsTypes.Length - 1] = RoomType.Combat;

                floors[i] = new TowerFloorData() { RoomTypes = roomsTypes };
            }

            // Map Configuration
            _data_TEST = response.Floors = floors;

            response.CurrentFloor = _currentFloor_TEST;

            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_ReqTowerNextFloor SendTowerNextFloor()
        {
            var res = new S2C_ReqTowerNextFloor();

            if (_currentFloor_TEST + 1 < _data_TEST.Length)
            {
                _currentFloor_TEST++;
            }
            else
            {
                _currentFloor_TEST = 0;
                res.IsTowerComplete = true;
            }

            res.Success = ErrorCode.Success;

            res.FloorIndex = _currentFloor_TEST;

            return res;
        }

        public static S2C_ResponseBase SendRunLost()
        {
            _currentFloor_TEST = 0;

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public static S2C_ReqGeneratedRoom SendGeneratedRoom(C2S_ReqGeneratedRoom msg)
        {
            var response = new S2C_ReqGeneratedRoom();

            var room = _roomsData_TEST[msg.FloorIndex][msg.IndexIndex];

            if (room == default)
            {
                switch (room.Item2)
                {
                    case RoomType.Combat:

                        var randomRooms = UnityEngine.Random.Range(1, 5);
                        var enemyNumber = new List<EnemyRaceType>();

                        for (int i = 0; i < randomRooms; i++)
                        {
                            enemyNumber.Add(EnemyRaceType.Goblin);
                        }

                        _runData_TEST.TotalCoins -= enemyNumber.Count;

                        room = (new CombatRoomData()
                        {
                            Enemies = enemyNumber
                            //{
                            //    EnemyRaceType.Goblin,
                            //    EnemyRaceType.Goblin,
                            //}
                        }, room.Item2);
                        break;
                    case RoomType.Treasure:
                        room = (new TreasureRoomData()
                        {

                        }, room.Item2);
                        break;
                    case RoomType.NPC:
                        room = (new NPCRoomData()
                        {

                        }, room.Item2);
                        break;
                    case RoomType.Trap:
                        room = (new TrapRoomData()
                        {

                        }, room.Item2);
                        break;
                    case RoomType.Boss:
                        room = (new BossRoomData()
                        {

                        }, room.Item2);
                        break;

                }

                _roomsData_TEST[msg.FloorIndex][msg.IndexIndex] = room;
            }

            response.Room = room.Item1;
            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_ReqPairsComparison SendComparePair(C2S_ReqPairsComparison msg)
        {
            var response = new S2C_ReqPairsComparison(msg.Pairs.Length);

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
                        _runData_TEST.Life = Math.Clamp(_runData_TEST.Life - compare.Difference, 0, 10);
                        // decrease player health with diff
                    }
                }
                else
                {
                    return new S2C_ReqPairsComparison(0) { Success = ErrorCode.Fail };
                }
            }

            response.Success = ErrorCode.Success;

            return response;
        }

        private static PairCompareResultBase GetCompareResult(PairCompare pair)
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

        private static PairCompareResultBase GetThresholdComp(PairCompare pair)
        {
            var diff = pair.EnemyValue - pair.PlayerValue;

            return new PairCompareThreshold()
            {
                Difference = Math.Abs(diff),
                Result = (PairCompareResultType)Math.Sign(diff),
                EnemyIndex = pair.EnemyIndex,
            };
        }

        public static S2C_ReqRewards SendRewards(C2S_ReqRewards msg)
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

        public static S2C_PlayerRunData SendPlayerRunData()
        {
            var response = new S2C_PlayerRunData();

            response.RunData = _runData_TEST;

            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_PlayerData SendPlayerData(C2S_ReqPlayerData msg)
        {
            var response = new S2C_PlayerData();

            var equipment = new PlayerEquipment();

            equipment.SetEquipment(BodyPart.Feets, EquipmentType.PoisonusHelmet, 0);
            equipment.SetEquipment(BodyPart.Hands, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Head, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Hips, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Legs, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Shoulders, EquipmentType.Default, 0);


            response.Data = new PlayerData()
            {
                Coins = 12,
                Life = 10,
                Equipment = equipment,
                EquipmentList =
                {
                    EquipmentType.PoisonusHelmet,
                    EquipmentType.Default,
                    EquipmentType.Default,
                    EquipmentType.Default,
                    EquipmentType.Default,
                    EquipmentType.Default,
                },
                Hero = new HeroData() { Hero = HeroType.Warrior },
                Intuition = 0
            };

            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_ReqRoomResult SendCombatRoomResult()
        {
            var response = new S2C_ReqRoomResult();

            response.ResultInfo = new CombatRoomResult()
            {
                IsPlayerWin = _runData_TEST.Life > 0, // verify if player indeed won
                TotalCoins = _runData_TEST.TotalCoins,
                EnemiesBeaten = 0,
                CoinsObtained = 0,
                LostCoins = 0,
                TotalLife = 0,
                Rewards = { new RewardInfo() { Type = RewardType.Equipment, EnumValue = 0 } }
            };


            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_ResponseBase SendTowerInfo()
        {
            return null;
        }
    }
}