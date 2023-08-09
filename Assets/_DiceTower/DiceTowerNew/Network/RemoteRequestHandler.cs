using System;
using System.Collections.Generic;

namespace DiceTowerNew 
{
    /// <summary>Remote version of the <see cref="IRequestHandler"/> that uses Azure as server database</summary>
    public class RemoteRequestHandler : IRequestHandler 
    {
        /// <summary>Make a request using a helper that will communicate with the GetCurrency CBS function</summary>
        /// <param name="s2c_ReqCurrency">Callback invoked when the request made process the data</param>
        public void GetPlayerCurrency(Action<S2C_ReqCurrency> s2c_ReqCurrency) { 
            //RemotePlayerDataHelper.GetPlayerCurrencyData(s2c_ReqCurrency);
        }

        public void ReqCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqComparePairs(C2S_ReqPairsComparison msg, Action<S2C_ReqPairsComparison> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqDiceRoll(C2S_ReqDiceRoll msg, Action<S2C_ReqDiceRoll> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqGeneratedRoom(C2S_ReqGeneratedRoom msg, Action<S2C_ReqGeneratedRoom> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqEndRun(Action<S2C_RunSummary> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqTower(C2S_ReqTower msg, Action<S2C_ReqTower> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqTowersInfo(Action<S2C_ResponseBase> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqReplaceEquipment(C2S_EquipmentValue msg, Action<S2C_ResponseBase> value)
        {
            throw new NotImplementedException();
        }

        public void ReqAddCurrency(C2S_ReqAddCurrency msg, Action<S2C_ResponseBase> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqUnlockedEquipments(Action<S2C_ReqUnlockedEquipments> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqUpgradeEquipment(C2S_EquipmentValue msg, Action<S2C_ReqUpgradeEquipment> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqEquipmentUpgradeCost(C2S_EquipmentValue msg, Action<S2C_ReqEquipmentCost> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult) {
            throw new NotImplementedException();
        }

        public void ReqNewEquipment(C2S_EquipmentValue msg, Action<S2C_ReqEquipment> value) { }
        public void ReqPVPDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqPVPStealRollDie(Action<S2C_ReqPVPStealRollDie> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqPVPPlayerDecision(C2S_ReqPVPPlayerDecision msg, Action<S2C_ResponseBase> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqPVPCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqNPCPlayerDecision(C2S_ReqNPCPlayerDecision msg, Action<S2C_ResponseBase> onResult)
        {

        }
        public void ReqBossRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            throw new NotImplementedException();
        }


        public void ReqNPCPlayerDecision(C2S_ReqNPCPlayerDecision msg, Action<S2C_ReqNPCMinigame> onResult)
        {

        }

        public void ReqBossDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqMinigameRPSPlayerDecision(C2S_ReqMinigameRPSPlayerDecision msg, Action<S2C_ReqMinigameRPS> onResult)
        {
            throw new NotImplementedException();
        }
        
        public void ReqNPCRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {

        }

        public void ReqOrcCompTypeChange(C2S_ReqOrcBossCompTypeChange msg, Action<S2C_ResponseBase> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqRandomReward(C2S_ReqRandomReward msg, Action<S2C_ReqRandomReward> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqTreasureRoomWheelPieces(Action<S2C_ReqTreasureWheelPieces> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqOrcDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqMergeDices(int firstDiceIndex, int secondDiceIndex)
        {
            throw new NotImplementedException();
        }

        public void ReqAbortRun(Action<S2C_ReqAbortRoom> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqGameLaunchData(Action<S2C_ReqGameLaunchData> onResult)
        {
            throw new NotImplementedException();
        }

        public void ReqCurrentEquipmentRunData(Action<S2C_ReqCurrentRunEquipment> onResult)
        {
            throw new NotImplementedException();
        }

        public void SaveCurrentData()
        {
            throw new NotImplementedException();
        }
    }
}
