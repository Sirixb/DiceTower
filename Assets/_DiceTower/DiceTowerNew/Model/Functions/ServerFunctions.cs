using DiceTower;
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

        public static S2C_ResponseBase SendTower(C2S_ReqTower msg)
        {
            // TODO: the real behavior is: if the tower doesn't exist, generate one, if exist get that data from playfab and return it.

            var towerIndex = msg.TowerIndex;

            // This is for testing
            var response = new S2C_ReqTower(3);

            var row1 = new RoomBaseData[]
            {
                new CombatRoomData()
                {
                    Enemies =
                    {
                        EnemyRaceType.Goblin,
                    },
                    IsUnlocked = true,
                },
                new CombatRoomData()
                {
                    Enemies =
                    {
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Goblin,
                    },

                },
                new CombatRoomData()
                {
                    Enemies =
                    {
                       EnemyRaceType.Rat,
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Rat,
                    }
                }
            };


            var row2 = new RoomBaseData[] 
            {
                new CombatRoomData()
                {
                    Enemies =
                    {
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Goblin,
                    }
                }
            };


            var row3 = new RoomBaseData[] 
            {
                new TreasureRoomData()
                {

                },
                new TrapRoomData()
                {

                },
                new CombatRoomData()
                {
                    Enemies =
                    {
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Goblin,
                       EnemyRaceType.Goblin,
                    },
                },
                new NPCRoomData()
                {

                }
            };

            response.RoomsPerRow[1] = row1;
            response.RoomsPerRow[0] = row2;
            response.RoomsPerRow[2] = row3;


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