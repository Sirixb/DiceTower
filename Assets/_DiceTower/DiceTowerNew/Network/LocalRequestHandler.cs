using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class LocalRequestHandler : IRequestHandler
    {
        private ServerFunctions ServerFunctions { get; }

        public LocalRequestHandler()
        {
            ServerFunctions = new ServerFunctions(new LocalDB());
        }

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
            //onResult(ServerFunctions.SendComparePair(msg));

            SafeInvoke(ServerFunctions.SendComparePair, onResult, msg);
        }

        public void ReqDiceRoll(C2S_ReqDiceRoll msg, Action<S2C_ReqDiceRoll> onResult)
        {
            //onResult(ServerFunctions.SendRollDices(msg));

            SafeInvoke(ServerFunctions.SendRollDices, onResult, msg);
        }

        public void ReqGeneratedRoom(C2S_ReqGeneratedRoom msg, Action<S2C_ReqGeneratedRoom> onResult)
        {
            //onResult(ServerFunctions.SendGeneratedRoom(msg));

            SafeInvoke(ServerFunctions.SendGeneratedRoom, onResult, msg);
        }

        public void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult)
        {
            //onResult(ServerFunctions.SendPlayerRunData());

            SafeInvoke(ServerFunctions.SendPlayerRunData, onResult);

        }

        public void ReqRunLost(Action<S2C_ResponseBase> onResult)
        {
            //onResult(ServerFunctions.SendRunLost());
            SafeInvoke(ServerFunctions.SendRunLost, onResult);
        }

        public void ReqTower(C2S_ReqTower msg, Action<S2C_ReqTower> onResult)
        {
            //onResult(ServerFunctions.SendTower(msg));

            SafeInvoke(ServerFunctions.SendTower, onResult, msg);

        }

        public void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult)
        {
            //onResult(ServerFunctions.SendTowerNextFloor());

            SafeInvoke(ServerFunctions.SendTowerNextFloor, onResult);
        }

        public void ReqTowersInfo(Action<S2C_ResponseBase> onResult)
        {
            //onResult(ServerFunctions.SendTowerInfo());

            SafeInvoke(ServerFunctions.SendTowerInfo, onResult);
        }

        private async void SafeInvoke<T1, T2>(Func<T1, Task<T2>> serverFunc, Action<T2> onResult, T1 msg) where T1: C2S_MessageBase where T2 : S2C_ResponseBase
        {
            Invoke(await serverFunc(msg), onResult);
        }

        private async void SafeInvoke<T2>(Func<Task<T2>> serverFunc, Action<T2> onResult)where T2 : S2C_ResponseBase
        {
            Invoke(await serverFunc(), onResult);
        }

        private void Invoke<T2>(T2 result, Action<T2> onResult) where T2 : S2C_ResponseBase
        {
            if (result.Success == ErrorCode.Success)
            {
                onResult(result);
            }
            else
            {
                Debug.LogError($"Result Error: '{result.GetType().Name}' ({result.ErrorMessage})");
            }
        }

        public void ReqCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            SafeInvoke(ServerFunctions.SendCombatRoomResult, onResult);
        }
    }
}
