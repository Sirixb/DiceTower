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
        public List<CombatRoomData> RoomsData { get; private set; }

        public S2C_ReqTower()
        {
            RoomsData = new List<CombatRoomData>();
        }
    }

    [Serializable]
    public class S2C_ReqPairsComparison : S2C_ResponseBase
    {
        // TODO: Abstract result type 
        // TODO: Also make this an array.
        public List<PairCompareResultBase> Results { get; private set; }

        public S2C_ReqPairsComparison()
        {
            Results = new List<PairCompareResultBase>();
        }
    }
}
