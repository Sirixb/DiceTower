using Newtonsoft.Json;
using System;

namespace DiceTowerNew
{
    public class C2S_MessageBase { }

    [Serializable]
    public class C2S_ReqDiceRoll : C2S_MessageBase
    {
        // How much dice in total (is the same as enemies alive)
        public int DiceCount { get; set; }
    }

    [Serializable]
    public class C2S_ReqTower : C2S_MessageBase
    {
        public TowerType Type { get; set; }
    }

    [Serializable]
    public class C2S_ReqDoubleBet : C2S_MessageBase
    {
        public bool IsBetDoubled { get; set; }
    }

    [Serializable]
    public class C2S_ReqPairsComparison : C2S_MessageBase
    {
        public PairCompare[] Pairs { get; set; }
    }

    [Serializable]
    public class C2S_ReqGeneratedRoom : C2S_MessageBase
    {
        public FloorInfo FloorInfo { get; set; }
    }

    [Serializable]
    public class C2S_EquipmentValue : C2S_MessageBase
    {
        [JsonProperty] public EquipmentType Type { get; set; }
        [JsonProperty] public AbstractEnum EquipValue { get; set; }
    }

    [Serializable]
    public class C2S_ReqRewards : C2S_MessageBase
    {
        [JsonProperty] public RewardInfo[] RewardsInfo { get; set; }
    }

    [Serializable]
    public class C2S_ReqAddCurrency : C2S_MessageBase
    {
        [JsonProperty] public CurrencyType Type { get; set; }
        [JsonProperty] public int Amount { get; set; }

    }

    [Serializable]
    public class C2S_ReqPVPPlayerDecision : C2S_MessageBase
    {
        [JsonProperty] public PVPPlayerDecision Decision { get; set; }
    }

    [Serializable]
    public class C2S_ReqNPCPlayerDecision : C2S_MessageBase
    {
        [JsonProperty] public NPCDecision Decision { get; set; }
    }

    [Serializable]
    public class C2S_ReqMinigameRPSPlayerDecision : C2S_MessageBase
    {
        [JsonProperty] public RockPaperScissorType Decision { get; set; }
    }

    [Serializable]
    public class C2S_ReqOrcBossCompTypeChange : C2S_MessageBase
    {
        [JsonProperty] public bool IsForceChange { get; set; }
        [JsonProperty] public ComparisonType ForcedCompType { get; set; } = ComparisonType.Even;
    }

    [Serializable]
    public class C2S_ReqRandomReward : C2S_MessageBase
    {
        [JsonProperty] public int Amount { get; set; }
        [JsonProperty] public RewardType Type { get; set; }
    }

}