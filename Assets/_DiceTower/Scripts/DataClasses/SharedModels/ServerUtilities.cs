using System;
using System.Collections.Generic;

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
                    RoomData roomData = GetRandomRoom(towerMap.floors[i].RoomData);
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

        public static (PlayerTowerProgress, NPCResponse) NpcUtility(NPCDecision npcChoice,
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

            return (playerTowerProgress, npcResponse);
        }
    }
}