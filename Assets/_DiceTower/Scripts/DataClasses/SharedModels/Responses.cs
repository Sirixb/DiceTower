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

    [Serializable]
    public class NPCResponse
    {
        public ResponseState responseState;
        public int coinsObtained;
        public string message;
    }

    [Serializable]
    public class TrapResponse
    {
        public ResponseState responseState;
        public int currentCoins;
        public int coinsObtained;
        public int step;
        public TrapFloor Floor;
        public string message;
    }

    public enum ResponseState
    {
        Indeterminated = 0,
        Success = 1,
        Error = 2
    }
}