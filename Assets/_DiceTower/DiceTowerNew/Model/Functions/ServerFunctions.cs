using System;
using System.Collections.Generic;

namespace DiceTowerNew
{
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

        // save this data in Playfab?
        private static int _currentFloor;
        private static TowerFloorData[] _data;

        public static S2C_ResponseBase SendTowerLayout(C2S_ReqTower msg)
        {
            // TODO: the real behavior is: if the tower doesn't exist, generate one, if exist get that data from playfab and return it.
            var response = new S2C_ReqTower();

            var random = new Random();

            var floorsCount = random.Next(3, 7);
            var floors = new TowerFloorData[floorsCount];

            for (int i = 0; i < floors.Length; i++)
            {
                // fix, from 1 to 3
                var roomsCount = random.Next(0, 3);

                // remove the "+1"
                var roomsTypes = new RoomType[roomsCount + 1];

                for (int j = 0; j < roomsCount; j++)
                {
                    roomsTypes[j] = (RoomType)random.Next(0, 4);
                }

                // remove
                roomsTypes[roomsTypes.Length - 1] = RoomType.Combat;

                floors[i] = new TowerFloorData() { RoomTypes = roomsTypes };
            }

            // Map Configuration
            _data = response.Floors = new TowerFloorData[]{ new TowerFloorData(){ RoomTypes = new RoomType[]{ RoomType.Treasure}}};//floors;

            response.CurrentFloor = _currentFloor;

            response.Success = ErrorCode.Success;

            return response;
        }

        public static S2C_ResponseBase SendRoomCompleteSuccess(C2S_ReqTowerNextFloor msg)
        {
            var res = new S2C_ReqTowerNextFloor();

            if (_currentFloor + 1 < _data.Length)
            {
                _currentFloor++;
            }
            else
            {
                _currentFloor = 0;
                res.IsTowerComplete = true;
            }

            res.Success = ErrorCode.Success;

            res.FloorIndex = _currentFloor;

            return res;
        }

        public static S2C_ResponseBase SendRunLost(C2S_ReqRunLost msg)
        {
            _currentFloor = 0;

            return new S2C_ResponseBase() { Success = ErrorCode.Success };
        }

        public static S2C_ResponseBase SendGeneratedRoom(C2S_ReqGeneratedRoom msg)
        {
            var response = new S2C_ReqGeneratedRoom();

            var room = default(IRoomBaseData);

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