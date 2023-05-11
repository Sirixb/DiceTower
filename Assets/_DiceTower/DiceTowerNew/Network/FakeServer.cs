using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class RequestFunctionSolver
    {
        private Dictionary<Type, Func<C2S_MessageBase, S2C_ResponseBase>> _functions;

        public RequestFunctionSolver()
        {
            _functions = new Dictionary<Type, Func<C2S_MessageBase, S2C_ResponseBase>>()
            {
                { typeof(C2S_ReqDiceRoll), x => ServerFunctions.SendRollDices(x as C2S_ReqDiceRoll) },
                { typeof(C2S_ReqTower),    x => ServerFunctions.SendTowerLayout(x as C2S_ReqTower) },
                { typeof(C2S_ReqPairsComparison),    x => ServerFunctions.SendComparePair(x as C2S_ReqPairsComparison) },
                { typeof(C2S_ReqGeneratedRoom),    x => ServerFunctions.SendGeneratedRoom(x as C2S_ReqGeneratedRoom) },
                { typeof(C2S_ReqTowerNextFloor),    x => ServerFunctions.SendRoomCompleteSuccess(x as C2S_ReqTowerNextFloor) },
                { typeof(C2S_ReqRunLost),    x => ServerFunctions.SendRunLost(x as C2S_ReqRunLost) },
                { typeof(C2S_ReqRewards),    x => ServerFunctions.SendRewards(x as C2S_ReqRewards) },
            };
        }

        public void CallFunction(C2S_MessageBase msg, S2cCallback callback)
        {
            var function = _functions[msg.GetType()];

            var result = function(msg);

            callback(result);
        }
    }
}
