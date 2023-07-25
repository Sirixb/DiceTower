using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public interface IRequestHandler
    {
        void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult);
        void ReqDiceRoll(C2S_ReqDiceRoll msg, Action<S2C_ReqDiceRoll> onResult);
        void ReqTower(C2S_ReqTower msg, Action<S2C_ReqTower> onResult);
        void ReqTowersInfo(Action<S2C_ResponseBase> onResult);
        void ReqEndRun(Action<S2C_RunSummary> onResult);
        void ReqPVPDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult);
        void ReqDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult);
        void ReqComparePairs(C2S_ReqPairsComparison msg, Action<S2C_ReqPairsComparison> onResult);
        void ReqGeneratedRoom(C2S_ReqGeneratedRoom msg, Action<S2C_ReqGeneratedRoom> onResult);
        void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult);
        void ReqCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult);
        void ReqReplaceEquipment(C2S_EquipmentValue msg, Action<S2C_ResponseBase> value);
        void ReqAddCurrency(C2S_ReqAddCurrency msg, Action<S2C_ResponseBase> onResult);
        void ReqUnlockedEquipments(Action<S2C_ReqUnlockedEquipments> onResult);
        void ReqUpgradeEquipment(C2S_EquipmentValue msg, Action<S2C_ReqUpgradeEquipment> onResult);
        void ReqEquipmentUpgradeCost(C2S_EquipmentValue msg, Action<S2C_ReqEquipmentCost> onResult);
        void ReqPVPPlayerDecision(C2S_ReqPVPPlayerDecision msg, Action<S2C_ResponseBase> onResult);
        void ReqPVPStealRollDie(Action<S2C_ReqPVPStealRollDie> onResult);
        void ReqPVPCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult);
        void ReqNPCPlayerDecision(C2S_ReqNPCPlayerDecision msg, Action<S2C_ReqNPCMinigame> onResult);
        void ReqNPCRoomActivityResult(Action<S2C_ReqRoomResult> onResult);
        void ReqMinigameRPSPlayerDecision(C2S_ReqMinigameRPSPlayerDecision msg, Action<S2C_ReqMinigameRPS> onResult);
        void GetPlayerCurrency(Action<S2C_ReqCurrency> onResult);
        void ReqNewEquipment(C2S_EquipmentValue msg, Action<S2C_ReqEquipment> onResult);
        void ReqBossRoomActivityResult(Action<S2C_ReqRoomResult> onResult);
        void ReqBossDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult);

        void ReqOrcDoubleBet(C2S_ReqDoubleBet msg, Action<S2C_ReqDoubleBet> onResult);
        void ReqCurrentEquipmentRunData(Action<S2C_ReqCurrentRunEquipment> onResult);
        void ReqOrcCompTypeChange(C2S_ReqOrcBossCompTypeChange msg, Action<S2C_ResponseBase> onResult);
        void ReqRandomReward(C2S_ReqRandomReward msg, Action<S2C_ReqRandomReward> onResult);
        void ReqTreasureRoomWheelPieces(Action<S2C_ReqTreasureWheelPieces> onResult);

        void ReqMergeDices(int firstDiceIndex, int secondDiceIndex);
        void ReqAbortRun(Action<S2C_ReqAbortRoom> onResult);
        void ReqGameLaunchData(Action<S2C_ReqGameLaunchData> onResult);
        void SaveCurrentData();
    }

    public class ClientMsgSender
    {
        private readonly IRequestHandler _server;

        public ClientMsgSender(IRequestHandler server)
        {
            _server = server;
        }

        public void MergeDices(int firstIndex, int secondIndex)
        {
            _server.ReqMergeDices(firstIndex, secondIndex);
        }

        public void ReqDiceRoll(int diceCount, Action<S2C_ReqDiceRoll> onResult)
        {
            var msg = new C2S_ReqDiceRoll()
            {
                DiceCount = diceCount,
            };

            _server.ReqDiceRoll(msg, onResult);
        }

        public void ReqTower(TowerType type, Action<S2C_ReqTower> onResult)
        {
            var msg = new C2S_ReqTower()
            {
                Type = type,
            };

            _server.ReqTower(msg, onResult);
        }

        public void SaveData()
        {
            _server.SaveCurrentData();
        }

        public void ReqEndRun(Action<S2C_RunSummary> onResult)
        {
            _server.ReqEndRun(onResult);
        }

        // TODO: This is for the home menu
        public void ReqTowersInfo(Action<S2C_ResponseBase> onResult)
        {
            _server.ReqTowersInfo(onResult);
        }


        public void ReqDoubleBet(bool isDoublingBet, Action<S2C_ReqDoubleBet> onResult)
        {
            var msg = new C2S_ReqDoubleBet()
            {
                IsBetDoubled = isDoublingBet
            };

            _server.ReqDoubleBet(msg, onResult);
        }

        public void ReqBossDoubleBet(bool isDoublingBet, Action<S2C_ReqDoubleBet> onResult)
        {
            var msg = new C2S_ReqDoubleBet()
            {
                IsBetDoubled = isDoublingBet
            };

            _server.ReqBossDoubleBet(msg, onResult);
        }

        public void ReqOrcDoubleBet(bool isDoublingBet, Action<S2C_ReqDoubleBet> onResult)
        {
            var msg = new C2S_ReqDoubleBet()
            {
                IsBetDoubled = isDoublingBet
            };

            _server.ReqOrcDoubleBet(msg, onResult);
        }

        public void ReqCurrentEquipmentRunData(Action<S2C_ReqCurrentRunEquipment> onResult)
        {
            _server.ReqCurrentEquipmentRunData(onResult);
        }

        public void ReqComparePairs(Action<S2C_ReqPairsComparison> onResult, params PairCompare[] comparisons)
        {
            var msg = new C2S_ReqPairsComparison()
            {
                Pairs = comparisons
            };

            _server.ReqComparePairs(msg, onResult);
        }

        public void ReqGeneratedRoom(int floorIndex, int roomIndex, int towerIndex, Action<S2C_ReqGeneratedRoom> onResult)
        {
            var msg = new C2S_ReqGeneratedRoom()
            {
                FloorInfo = new FloorInfo { FloorIndex = floorIndex, RoomIndex = roomIndex, TowerIndex = towerIndex }
            };

            _server.ReqGeneratedRoom(msg, onResult);
        }

        public void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult)
        {
            _server.ReqTowerNextFloor(onResult);
        }

        public void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult)
        {
            _server?.ReqPlayerRunData(onResult);
        }

        /// <summary>'Amount's' negative values means substract.</summary>
        public void ReqAddCurrency(CurrencyType type, int amount, Action<S2C_ResponseBase> onResult)
        {
            var msg = new C2S_ReqAddCurrency()
            {
                Type = type,
                Amount = amount,
            };

            _server.ReqAddCurrency(msg, onResult);
        }

        public void ReqReplaceEquipment(EquipmentType type, AbstractEnum equipValue, Action<S2C_ResponseBase> onResult)
        {
            var msg = new C2S_EquipmentValue()
            {
                Type = type,
                EquipValue = equipValue,
            };

            _server.ReqReplaceEquipment(msg, onResult);
        }

        public void ReqUnlockedEquipments(Action<S2C_ReqUnlockedEquipments> onResult)
        {
            _server.ReqUnlockedEquipments(onResult);
        }

        public void ReqUpgradeEquipment(EquipmentType type, AbstractEnum equipValue, Action<S2C_ReqUpgradeEquipment> onResult)
        {
            var msg = new C2S_EquipmentValue()
            {
                Type = type,
                EquipValue = equipValue
            };

            _server.ReqUpgradeEquipment(msg, onResult);
        }

        public void ReqEquipmentUpgradeCost(EquipmentType type, AbstractEnum equipValue, Action<S2C_ReqEquipmentCost> onResult)
        {
            var msg = new C2S_EquipmentValue()
            {
                Type = type,
                EquipValue = equipValue
            };

            _server?.ReqEquipmentUpgradeCost(msg, onResult);
        }

        public void ReqCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            _server.ReqCombatRoomActivityResult(onResult);
        }

        /// <summary>Get the currency of the player according the <see cref="IRequestHandler"/> source</summary>
        /// <param name="onResult">Callback invoked when the request has a result</param>
        public void ReqGetCurrency(Action<S2C_ReqCurrency> onResult) => _server?.GetPlayerCurrency(onResult);

        public void ReqNewEquipment(EquipmentType type, AbstractEnum equipValue, Action<S2C_ReqEquipment> onResult)
        {
            var msg = new C2S_EquipmentValue()
            {
                Type = type,
                EquipValue = equipValue,
            };

            _server?.ReqNewEquipment(msg, onResult);
        }

        public void ReqOrcCompTypeChange(bool isForce, ComparisonType forcedCompType, Action<S2C_ResponseBase> onResult)
        {
            var msg = new C2S_ReqOrcBossCompTypeChange()
            {
                IsForceChange = isForce,
                ForcedCompType = forcedCompType,
            };

            _server.ReqOrcCompTypeChange(msg, onResult);

        }

        public void ReqPVPPlayerDecision(PVPPlayerDecision decision, Action<S2C_ResponseBase> onResult)
        {
            var msg = new C2S_ReqPVPPlayerDecision()
            {
                Decision = decision,
            };

            _server.ReqPVPPlayerDecision(msg, onResult);
        }

        public void ReqPVPDoubleBet(bool isDoublingBet, Action<S2C_ReqDoubleBet> onResult)
        {
            var msg = new C2S_ReqDoubleBet()
            {
                IsBetDoubled = isDoublingBet
            };

            _server.ReqPVPDoubleBet(msg, onResult);
        }

        public void ReqPVPStealRollDie(Action<S2C_ReqPVPStealRollDie> onResult)
        {
            _server.ReqPVPStealRollDie(onResult);
        }

        public void ReqPVPCombatRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            _server.ReqPVPCombatRoomActivityResult(onResult);
        }

        public void ReqNPCPlayerDecision(NPCDecision decision, Action<S2C_ReqNPCMinigame> onResult)
        {
            var msg = new C2S_ReqNPCPlayerDecision()
            {
                Decision = decision,
            };

            _server.ReqNPCPlayerDecision(msg, onResult);
        }
        
        public void ReqNPCRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            _server.ReqNPCRoomActivityResult(onResult);
        }
        
        public void ReqMinigameRPSPlayerDecision(RockPaperScissorType decision, Action<S2C_ReqMinigameRPS> onResult)
        {
            var msg = new C2S_ReqMinigameRPSPlayerDecision()
            {
                Decision = decision,
            };

            _server.ReqMinigameRPSPlayerDecision(msg, onResult);
        }
        
        public void ReqBossRoomActivityResult(Action<S2C_ReqRoomResult> onResult)
        {
            _server.ReqBossRoomActivityResult(onResult);
        }

        public void ReqRandomReward(RewardType rewardType, int amount, Action<S2C_ReqRandomReward> onResult)
        {
            var msg = new C2S_ReqRandomReward()
            {
                Amount = amount,
                Type = rewardType,
            };

            _server.ReqRandomReward(msg, onResult);
        }

        public void ReqTreasureRoomWheelPieces(Action<S2C_ReqTreasureWheelPieces> onResult)
        {
            _server.ReqTreasureRoomWheelPieces(onResult);
        }

        public void ReqAbortRun(Action<S2C_ReqAbortRoom> onResult)
        {
            _server.ReqAbortRun(onResult);
        }

        public void ReqGameLaunchData(Action<S2C_ReqGameLaunchData> onResult)
        {
            _server.ReqGameLaunchData(onResult);
        }
    }
}