using DiceTower.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceTowerNew
{
    public enum ErrorCode
    {
        Fail,
        Success
    }

    // S2C = "Server to client"
    public class S2C_ResponseBase
    {
        public ErrorCode Success { get; set; }
        public string ErrorMessage { get; set; } = null;
    }

    [Serializable]
    public class S2C_ReqDiceRoll : S2C_ResponseBase
    {
        public List<Die> Dice { get; private set; }
        public SetType Set { get; set; }
        public S2C_ReqDiceRoll()
        {
            Dice = new List<Die>();
        }
    }

    [Serializable]
    public class S2C_ReqTower : S2C_ResponseBase
    {
        /// <summary>Rooms per row, sequential, index 0 is the first row</summary>
        public TowerFloorData[] Floors { get; set; }
        [JsonIgnore] public int TotalRoomCount => Floors.Sum(x => x.RoomTypes.Length);
        public int CurrentFloor { get; set; }

        public string TowerNameID { get; set; } // localization

        public S2C_ReqTower()
        {
        }
    }

    [Serializable]
    public class S2C_ReqPairsComparison : S2C_ResponseBase
    {
        // TODO: make this an array.
        public PairCompareResultBase[] Results { get; protected set; }

        // A deserializer might need this
        protected S2C_ReqPairsComparison() { }

        public S2C_ReqPairsComparison(int arraySize)
        {
            if (arraySize > 0)
            {
                Results = new PairCompareResultBase[arraySize];
            }
        }
    }

    [Serializable]
    public class S2C_ReqGeneratedRoom : S2C_ResponseBase
    {
        public IRoomBaseData Room { get; set; }
    }

    [Serializable]
    public class S2C_ReqTowerNextFloor : S2C_ResponseBase
    {
        public int FloorIndex { get; set; }

        public bool IsTowerComplete { get; set; }
    }

    [Serializable]
    public class S2C_ReqCurrency : S2C_ResponseBase
    {
        public Dictionary<CurrencyType, int> Currencies { get; set; }
    }

    [Serializable]
    public class S2C_ReqRewards : S2C_ResponseBase
    {
        public List<RewardInfo> Rewards { get; set; }

        public S2C_ReqRewards()
        {
            Rewards = new List<RewardInfo>();
        }
    }

    [Serializable]
    public class S2C_PlayerData : S2C_ResponseBase
    {
        public PlayerData Data { get; set; }
    }

    [Serializable]
    public class S2C_PlayerRunData : S2C_ResponseBase
    {
        public PlayerRunData RunData { get; set; }
    }

    [Serializable]
    public class S2C_ReqRoomResult : S2C_ResponseBase
    {
        public ActivityResult ResultInfo { get; set; }
    }
}
