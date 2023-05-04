using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    // this has to be in a dll
    public class ServerFunctions
    {
        public static S2C_ResponseBase SendRollDices(C2S_ReqDiceRoll msg)
        {
            var diceResponse = new S2C_ReqDiceRoll();

            var random = new Random();

            for (int i = 0; i < msg.DiceCount; i++)
            {
                var enhancements = GetEnhancements(msg.Equipment.GetEquipment(i));

                var dieValue = enhancements.DieValues[random.Next(0, 6)];

                diceResponse.Dice.Add(new Die()
                {
                    DieValue = dieValue,
                    IsCritic = 0 > random.Next(0, 100),
                    Status = enhancements.Status

                });
            }
            diceResponse.Success = ErrorCode.Success;

            return diceResponse;
        }

        // This function contains design data.
        private static EquipmentEnhancements GetEnhancements(Equipment equipment)
        {
            // Testing
            switch (equipment.EquipmentType)
            {
                case EquipmentType.Default:
                    return new EquipmentEnhancements()
                    {
                        DieValues = { 1, 2, 3, 4, 5, 6 },
                        Life = 0,
                        Intuition = 0,
                        Status = Status.None
                    };
                case EquipmentType.PoisonusHelmet:
                    return new EquipmentEnhancements()
                    {
                        DieValues = { -1, 2, 0, 4, -5, 8 },
                        Life = 0,
                        Intuition = 0,
                        Status = Status.Poison
                    };
                default:
                    return null;
            }
        }

        public static S2C_ResponseBase SendTowerLayout(C2S_ReqTower msg)
        {
            // TODO: the real behavior is: if the tower doesn't exist, generate one, if exist get that data from playfab and return it.
            var towerIndex = msg.TowerIndex;

            var response = new S2C_ReqTower(3);

            // Map Configuration
            response.Floors[0] = new TowerFloorData()
            {
                RoomTypes = new RoomType[] { RoomType.Combat },
                IsFloorUnLocked = true
            };

            response.Floors[1] = new TowerFloorData()
            {
                RoomTypes = new RoomType[] { RoomType.Combat, RoomType.NPC, RoomType.Treasure },
                IsFloorUnLocked = false
            };

            response.Floors[2] = new TowerFloorData()
            {
                RoomTypes = new RoomType[] { RoomType.Trap, RoomType.NPC },
                IsFloorUnLocked = false
            };

            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_ReqGeneratedRoom SendGeneratedRoom(C2S_ReqGeneratedRoom msg)
        {
            var response = new S2C_ReqGeneratedRoom();

            var room = default(RoomBaseData);

            switch (msg.RoomType)
            {
                case RoomType.Combat:

                    var randomRooms = UnityEngine.Random.Range(1, 5);
                    var enemyNumber = new List<EnemyRaceType>();

                    for (int i = 0; i < randomRooms; i++)
                    {
                        enemyNumber.Add(EnemyRaceType.Goblin);
                    }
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
                case RoomType.Boss:
                    room = new NPCRoomData()
                    {

                    };
                    break;

            }

            response.Room = room;
            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_ResponseBase SendComparePair(C2S_ReqPairsComparison msg)
        {
            var response = new S2C_ReqPairsComparison(msg.Pairs.Length);

            for (int i = 0; i < msg.Pairs.Length; i++)
            {
                var pair = msg.Pairs[i];

                var compare = GetCompareResult(pair);

                if (compare != null)
                {
                    response.Results[i] = compare;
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
    }
}