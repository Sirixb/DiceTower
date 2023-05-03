using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
    }

    [Serializable]
    public class S2C_ReqDiceRoll : S2C_ResponseBase
    {
        public List<Die> Dice { get; private set; }

        public S2C_ReqDiceRoll()
        {
            Dice = new List<Die>();
        }
    }

    [Serializable]
    public class S2C_ReqTower : S2C_ResponseBase
    {
        /// <summary>Rooms per row, sequential, index 0 is the first row</summary>
        public RoomType[][] RoomsPerRow { get; private set; }
        [JsonIgnore] public int TotalRoomCount => RoomsPerRow.Sum(x => x.Length);
        public List<(int, int)> RoomsUnlocked { get; private set; }

        public string TowerNameID { get; set; } // localization

        // Deserializer needs this.
        protected S2C_ReqTower() { }

        public S2C_ReqTower(int size)
        {
            RoomsUnlocked = new List<(int, int)>();
            RoomsPerRow = new RoomType[size][];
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
        public RoomBaseData Room { get; set; }
    }
}
