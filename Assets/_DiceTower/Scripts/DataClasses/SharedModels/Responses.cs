using _DiceTower.Scripts.DataClasses.SharedModels;
using System;
using System.Collections.Generic;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData.TheStrawWarriorsModel;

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
    public class Response {
        public ResponseState responseState;
        public string message;

        public enum ResponseState {
            Indeterminated = 0,
            Success = 1,
            Error = 2
        }
    }

    [Serializable]
    public class CompletedRoomResponse : Response {
        //public RoomData roomData;
        public int roomIndex;
        public int newFloor;
    }

    [Serializable]
    public class RouletteResponse : Response {
        public TreasureData rouletteData;
        public Prize chosen;
    }

    [Serializable]
    public class NPCResponse : Response {
        public int coinsObtained;
    }
    
    [Serializable]
    public class RollDicesResponse : Response {
        public List<DiceResponse> dices;
    }


    #region Minigame Responses
    public interface IMinigameResponse {
        public MinigameResult MinigameResult { get; set; }
        public MinigameRewardModel[] MinigameRewardModels { get; set; }

    }

    [Serializable] public class RPSResponse : Response, IMinigameResponse {
        public RockPaperScissorType NPCResultType;

        public MinigameRewardModel[] MinigameRewardModels { get; set; }
        public MinigameResult MinigameResult { get; set; }
    }

    [Serializable] public class TrapResponse : Response, IMinigameResponse {
        public int currentCoins;
        public int coinsObtained;
        public int step;
        public TrapFloor Floor;

        public MinigameRewardModel[] MinigameRewardModels { get; set; }
        public MinigameResult MinigameResult { get; set; }
    }

    [Serializable] public class TSWResponse : Response, IMinigameResponse {
        public bool isMinigameFinished;

        public WarriorsGrid warriorsGrid;
        public byte warriorsBombLenght;
        public byte quantityDefinedToDefeat;
        public List<byte> playedWarriors;

        public WarriorsDefeatedPrizeModel warriorsDefeatedPrizeModel;
        
        public MinigameRewardModel[] MinigameRewardModels { get; set; }
        public MinigameResult MinigameResult { get; set; }
    }

    #endregion Minigame Responses
}