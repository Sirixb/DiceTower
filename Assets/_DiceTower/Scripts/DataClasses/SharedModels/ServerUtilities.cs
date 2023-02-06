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
    }
}