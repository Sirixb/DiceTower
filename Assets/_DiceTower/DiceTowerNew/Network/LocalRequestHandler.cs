using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class LocalRequestHandler : IRequestHandler
    {
        /// <summary>
        /// TODO: Get the info from some file using SaveDataManager or somenthing like that
        /// </summary>
        /// <param name="s2c_ReqCurrency"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void GetPlayerCurrency(Action<S2C_ReqCurrency> s2c_ReqCurrency) 
        {
            throw new NotImplementedException();
        }

        public void ReqComparePairs(C2S_ReqPairsComparison msg, Action<S2C_ReqPairsComparison> onResult)
        {
            onResult(ServerFunctions.SendComparePair(msg));
        }

        public void ReqDiceRoll(C2S_ReqDiceRoll msg, Action<S2C_ReqDiceRoll> onResult)
        {
            onResult(ServerFunctions.SendRollDices(msg));
        }

        public void ReqGeneratedRoom(C2S_ReqGeneratedRoom msg, Action<S2C_ReqGeneratedRoom> onResult)
        {
            onResult(ServerFunctions.SendGeneratedRoom(msg));
        }

        public void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult)
        {
            onResult(ServerFunctions.SendPlayerRunData());
        }

        public void ReqRunLost(Action<S2C_ResponseBase> onResult)
        {
            onResult(ServerFunctions.SendRunLost());

        }

        public void ReqTower(C2S_ReqTower msg, Action<S2C_ReqTower> onResult)
        {
            onResult(ServerFunctions.SendTower(msg));
        }

        public void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult)
        {
            onResult(ServerFunctions.SendTowerNextFloor());
        }

        public void ReqTowersInfo(Action<S2C_ResponseBase> onResult)
        {
            onResult(ServerFunctions.SendTowerInfo());

        }
    }
}
