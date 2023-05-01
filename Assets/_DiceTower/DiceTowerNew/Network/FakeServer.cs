using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class FakeServer
    {
        private Dictionary<Type, Func<C2S_MessageBase, S2C_ResponseBase>> _functions;

        public FakeServer()
        {
            _functions = new Dictionary<Type, Func<C2S_MessageBase, S2C_ResponseBase>>()
            {
                { typeof(C2S_DiceRoll), SendRollDice }
            };
        }

        private S2C_ResponseBase SendRollDice(C2S_MessageBase msg)
        {
            return (S2C_ResponseBase)ServerFunctions.RollDices(msg as C2S_DiceRoll);
        }

        public void CallFunction(C2S_MessageBase msg, S2cCallback callback)
        {
            var function = _functions[msg.GetType()];

            var result = function(msg);

            callback(result);
        }
    }
}
