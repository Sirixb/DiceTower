using DiceTower.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor.Android;

namespace DiceTowerNew
{
    public class ServerFunctions
    {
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

            var runEquipment = runData.Equipment.GetAllEquipment().OrderBy(x => random.Next());
            var equipmentLevel = 0;

            var equipments = await _db.GetEquipmentsData();

            for (int i = 0; i < msg.DiceCount; i++)
            {
                var item = runEquipment.ElementAt(i);

                var die = equipments[item][equipmentLevel].Dices[random.Next(0, 6)];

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
                var roomData = new IRoomBaseData[floorsCount][];

                for (int i = 0; i < towerInfo.Floors.Length; i++)
                {
                    // fix, from 1 to 3
                    var roomsCount = random.Next(0, 3);

                    // remove the "+1"
                    var count = roomsCount + 1;

                    var roomsTypes = new RoomType[count];
                    roomData[i] = new IRoomBaseData[count];

                    for (int j = 0; j < roomsCount; j++)
                    {
                        roomsTypes[j] = (RoomType)random.Next(0, 4);
                    }

                    // remove
                    roomsTypes[roomsTypes.Length - 1] = RoomType.Combat;

                    towerInfo.Floors[i] = new TowerFloorInfo() { RoomTypes = roomsTypes };
                }

                await _db.WriteRoomsData(roomData);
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

        public async Task<S2C_RunSummary> SendEndRun()
        {
            await _db.WriteFloorInfo(0, 0);

            var runData = await _db.GetPlayerRunData();

            var runResult = new RunResult()
            {
                IsPlayerWin = runData.IsRunWin,
                TotalEnemiesBeaten = runData.TotalEnemiesBeaten,
                Rewards = runData.RewardsObtained.ToArray(),
                TotalCoins = runData.TotalCoins,
            };

            var response = new S2C_RunSummary()
            {
                Result = runResult,

                Success = ErrorCode.Success,
            };

            var playerData = await _db.GetPlayerData();
            playerData.Equipment = runData.Equipment;

            await _db.WritePlayerData(playerData);

            // restart
            await _db.ClearRoomData();
            await _db.ClearTowerInfo();
            await _db.ClearRunData();

            return response;
        }

        public async Task<S2C_ReqGeneratedRoom> SendGeneratedRoom(C2S_ReqGeneratedRoom msg)
        {
            var response = new S2C_ReqGeneratedRoom();

            var rooms = await _db.GetCurrentRooms();

            var rundata = await _db.GetPlayerRunData();

            var floorIndex = msg.FloorInfo.FloorIndex;
            var roomIndex = msg.FloorInfo.RoomIndex;

            var room = rooms[floorIndex][roomIndex];

            if (room == null)
            {
                var towerInfo = await _db.GetCurrentTowerInfo();
                var roomType = towerInfo.Floors[floorIndex].RoomTypes[roomIndex];

                switch (roomType)
                {
                    case RoomType.Combat:

                        var randomRooms = UnityEngine.Random.Range(1, 5);
                        var enemies = new EnemyRaceType[randomRooms];

                        for (int i = 0; i < randomRooms; i++)
                        {
                            enemies[i] = EnemyRaceType.Goblin;
                        }

                        rundata.TotalCoins -= enemies.Length;

                        room = new CombatRoomData()
                        {
                            Enemies = enemies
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

                await _db.WriteRoomsData(rooms);
            }


            //TODO: ---- Remove this, life should not be restarted!---------------
            rundata.Life = 20;
            //-------------------------

            await _db.WriteFloorInfo(floorIndex, roomIndex);
            await _db.WritePlayerRunData(rundata);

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
                        runData.Life = Math.Clamp(runData.Life - compare.Difference, 0, 30);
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

            var data = await _db.GetCurrentRoomData() as CombatRoomData;

            // TODO: has to take into account if the bet was increased, and which types of enemies change the amount of coins bet
            var coinsBet = data.Enemies.Length;

            var randomReward = GetRandomReward();

            if (randomReward.Type == RewardType.Currency)
            {
                playerRunData.TotalCoins += coinsBet * 2;
                randomReward.Amount = coinsBet;
            }
            else
            {
                playerRunData.TotalCoins += coinsBet;
            }

            response.ResultInfo = new CombatRoomResult()
            {
                IsPlayerWin = playerRunData.Life > 0,
                TotalCoins = playerRunData.TotalCoins,
                EnemiesBeaten = data.Enemies.Length,
                CoinsObtained = coinsBet,
                LostCoins = playerRunData.Life > 0 ? 0 : coinsBet,
                TotalLife = playerRunData.Life,
                Rewards = { randomReward }
            };


            response.Success = ErrorCode.Success;

            await _db.WritePlayerRunData(playerRunData);

            return response;
        }

        private static RewardInfo GetRandomReward()
        {
            var random = new Random();


            var types = Enum.GetValues(typeof(RewardType));

            
            var type = (RewardType)types.GetValue(random.Next(1, types.Length));
            var enumValue = 0;

            if (type == RewardType.Equipment)
            {
                var equipmentLength = Enum.GetValues(typeof(EquipmentType)).Length;

                enumValue = random.Next(1, equipmentLength);
            }
            else if (type == RewardType.Currency)
            {
                var equipmentLength = Enum.GetValues(typeof(CurrencyType)).Length;

                // for now let it be, coins
                enumValue = 1;//random.Next(1, equipmentLength);
            }

            return new RewardInfo { Type = type, EnumValue = enumValue, Amount = 1 };
        }

        public async Task<S2C_ResponseBase> SendTowerInfo()
        {
            return null;
        }
    }
}