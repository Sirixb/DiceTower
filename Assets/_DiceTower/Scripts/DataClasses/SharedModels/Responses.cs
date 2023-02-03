using System;

namespace _DiceTower.Scripts.DataClasses
{
    [Serializable]
    public class EnterRoomResponse
    {
        public RoomData roomData;
        public int floor;
        public int roomIndex;
    }

    [Serializable]
    public class CompletedRoomResponse
    {
        //public RoomData roomData;
        public int roomIndex;
        public int newFloor;
    }

    [Serializable]
    public class RouletteResponse
    {
        public TreasureData rouletteData;
        public Prize chosen;
    }
}