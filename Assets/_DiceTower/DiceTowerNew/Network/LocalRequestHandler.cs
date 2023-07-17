using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public class LocalRequestHandler : IRequestHandler
    {
        private ServerFunctions ServerFunctions { get; }

        public LocalRequestHandler(GameAssetsManager assetDatabase)
        {
            ServerFunctions = new ServerFunctions(new LocalDB(assetDatabase));
        }

        /// <summary>
        /// TODO: Get the info from some file using SaveDataManager or somenthing like that
        /// </summary>
        /// <param name="s2c_ReqCurrency"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void GetPlayerCurrency(Action<S2C_ReqCurrency> onResult)
        {
            SafeInvoke(ServerFunctions.SendReqPlayerCurrency, onResult);
        }

        public void ReqPVPDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult)
        {
            SafeInvoke(ServerFunctions.SendPVPDoublingBetResult, onResult, msg);
        }
        
        public void ReqDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult)
        {
            SafeInvoke(ServerFunctions.SendDoublingBetResult, onResult, msg);
        }
        
        public void ReqComparePairs(C2S_ReqPairsComparison msg, Action<S2C_ReqPairsComparison> onResult)
        {
            SafeInvoke(ServerFunctions.SendComparePair, onResult, msg);
        }

        public void ReqCurrentEquipmentRunData(Action<S2C_ReqCurrentRunEquipment> onResult)
        {
            SafeInvoke(ServerFunctions.GetRunEquipment, onResult);
        }

        public void SaveCurrentData()
        {
            ServerFunctions.ReqSaveData();
            // :D
        }

        public void ReqDiceRoll(C2S_ReqDiceRoll msg, Action<S2C_ReqDiceRoll> onResult)
        {
            SafeInvoke(ServerFunctions.SendRollDices, onResult, msg);
        }

        public void ReqMergeDices(int firstDiceIndex, int secondDiceIndex)
        {
            ServerFunctions.MergeDices(firstDiceIndex, secondDiceIndex);
        }

        public void ReqGeneratedRoom(C2S_ReqGeneratedRoom msg, Action<S2C_ReqGeneratedRoom> onResult)
        {
            SafeInvoke(ServerFunctions.SendGeneratedRoom, onResult, msg);
        }

        public void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult)
        {
            SafeInvoke(ServerFunctions.SendPlayerRunData, onResult);
        }

        public void ReqEndRun(Action<S2C_RunSummary> onResult)
        {
            SafeInvoke(ServerFunctions.SendEndRun, onResult);
        }

        public void ReqTower(C2S_ReqTower msg, Action<S2C_ReqTower> onResult)
        {
            SafeInvoke(ServerFunctions.SendTower, onResult, msg);
        }

        public void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult)
        {
            SafeInvoke(ServerFunctions.SendTowerNextFloor, onResult);
        }

        public void ReqTowersInfo(Action<S2C_ResponseBase> onResult)
        {
            SafeInvoke(ServerFunctions.SendTowerInfo, onResult);
        }

        public void ReqCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            SafeInvoke(ServerFunctions.SendCombatRoomResult, onResult);
        }

        public void ReqReplaceEquipment(C2S_EquipmentValue msg, Action<S2C_ResponseBase> onResult)
        {
            SafeInvoke(ServerFunctions.SendReplaceEquipment, onResult, msg);

        }

        public void ReqAddCurrency(C2S_ReqAddCurrency msg, Action<S2C_ResponseBase> onResult)
        {
            SafeInvoke(ServerFunctions.SendAddCurrency, onResult, msg);

        }

        public void ReqUnlockedEquipments(Action<S2C_ReqUnlockedEquipments> onResult)
        {
            SafeInvoke(ServerFunctions.SendUnlockedEquipments, onResult);
        }

        public void ReqUpgradeEquipment(C2S_EquipmentValue msg, Action<S2C_ReqUpgradeEquipment> onResult)
        {
            SafeInvoke(ServerFunctions.SendUpgradeEquipment, onResult, msg);
        }

        public void ReqEquipmentUpgradeCost(C2S_EquipmentValue msg, Action<S2C_ReqEquipmentCost> onResult)
        {
            SafeInvoke(ServerFunctions.SendEquipmentCost, onResult, msg);
        }

        public void ReqPVPPlayerDecision(C2S_ReqPVPPlayerDecision msg, Action<S2C_ResponseBase> onResult)
        {
            SafeInvoke(ServerFunctions.SendPVPPlayerDecision, onResult, msg);
        }
        
        public void ReqPVPStealRollDie(Action<S2C_ReqPVPStealRollDie> onResult)
        {
            SafeInvoke(ServerFunctions.SendPVPStealRollDie, onResult);
        }

        public void ReqPVPCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            SafeInvoke(ServerFunctions.SendPVPCombatRoomResult, onResult);
        }

        public void ReqNPCPlayerDecision(C2S_ReqNPCPlayerDecision msg, Action<S2C_ReqNPCMinigame> onResult)
        {
            SafeInvoke(ServerFunctions.SendNPCPlayerDecision, onResult, msg);
        }

        public void ReqNPCRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            SafeInvoke(ServerFunctions.SendNPCRoomActivityResult, onResult);
        }

        public void ReqMinigameRPSPlayerDecision(C2S_ReqMinigameRPSPlayerDecision msg, Action<S2C_ReqMinigameRPS> onResult)
        {
            SafeInvoke(ServerFunctions.SendMinigameRPSRequest, onResult, msg);
        }

        public void ReqBossRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            SafeInvoke(ServerFunctions.SendBossRoomResult, onResult);
        }

        public void ReqBossDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult)
        {
            SafeInvoke(ServerFunctions.SendBossDoubleBetEquipment, onResult, msg);

        }

        public void ReqOrcDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult)
        {
            SafeInvoke(ServerFunctions.SendOrcDoubleBetEquipment, onResult, msg);

        }

        public void ReqOrcCompTypeChange(C2S_ReqOrcBossCompTypeChange msg, Action<S2C_ResponseBase> onResult)
        {
            SafeInvoke(ServerFunctions.SendOrcBossRoomCompType, onResult, msg);

        }

        private void SafeInvoke<T1, T2>(Func<T1, T2> serverFunc, Action<T2> onResult, T1 msg) where T1 : C2S_MessageBase where T2 : S2C_ResponseBase
        {
            Invoke(serverFunc(msg), onResult);
        }

        private void SafeInvoke<T2>(Func<T2> serverFunc, Action<T2> onResult) where T2 : S2C_ResponseBase
        {
            Invoke(serverFunc(), onResult);
        }


        private void Invoke<T2>(T2 result, Action<T2> onResult) where T2 : S2C_ResponseBase
        {
            if (result.Success == ErrorCode.Success)
            {
                onResult(result);
            }
            else
            {
                UnityEngine.Debug.LogError($"Result Error: '{result.GetType().Name}' ({result.ErrorMessage})");
            }
        }

        public void ReqNewEquipment(C2S_EquipmentValue msg, Action<S2C_ReqEquipment> onResult)
        {
             SafeInvoke(ServerFunctions.SendNewEquipment, onResult, msg);
        }

        public void ReqRandomReward(C2S_ReqRandomReward msg, Action<S2C_ReqRandomReward> onResult)
        {
            SafeInvoke(ServerFunctions.SendRandomReward, onResult, msg);
        }

        public void ReqTreasureRoomWheelPieces(Action<S2C_ReqTreasureWheelPieces> onResult)
        {
            SafeInvoke(ServerFunctions.SendTresureRoomPieces, onResult);
        }

        public void ReqAbortRun(Action<S2C_ReqAbortRoom> onResult)
        {
            SafeInvoke(ServerFunctions.SendAbortRun, onResult);
        }

        public void ReqGameLaunchData(Action<S2C_ReqGameLaunchData> onResult)
        {
            SafeInvoke(ServerFunctions.SendReqGameLaunchData, onResult);
        }
    }
}
