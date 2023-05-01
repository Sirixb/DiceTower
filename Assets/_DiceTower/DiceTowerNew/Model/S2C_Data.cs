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
    public struct Die
    {
        public int DieValue { get; set; }
        public Status Status { get; set; }
        public bool IsCritic { get; set; }
    }

    [Serializable]
    public class S2C_DiceRoll : S2C_ResponseBase
    {
        public List<Die> Dice { get; private set; }

        public S2C_DiceRoll()
        {
            Dice = new List<Die>();
        }

        public ErrorCode Success { get; set; }
    }




}
