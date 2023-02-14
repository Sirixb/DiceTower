using _DiceTower.Scripts.DataClasses.SharedModels;
using System;

namespace _DiceTower.Scripts.DataClasses
{
    [Serializable]
    public class EnterRoomResponse
    {
        public Response response;
        public RoomData roomData;
        public int floor;
        public int roomIndex;
        public bool isAbleToEnter;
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
        public Response response;
        public int coinsObtained;
    }


    #region Minigame Responses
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

    [Serializable]
    public class RPSResponse {
        public Response response;
        public MinigameResult MinigameResult;
        public RockPaperScissorType NPCResultType;
        public MinigameRewardModel[] minigameRewardModels;
    }
    #endregion

    [Serializable] public class Response{
        public ResponseState responseState;
        public string message;
    }

    public enum ResponseState
    {
        Indeterminated = 0,
        Success = 1,
        Error = 2
    }
}