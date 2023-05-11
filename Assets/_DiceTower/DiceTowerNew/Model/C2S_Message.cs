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
        public int TowerIndex { get; set; }
    }

    [Serializable]
    public class C2S_ReqPairsComparison : C2S_MessageBase
    {
        public PairCompare[] Pairs { get; set; }
    }
    
    [Serializable]
    public class C2S_ReqGeneratedRoom : C2S_MessageBase
    {
        public int FloorIndex { get; set; }
        public int IndexIndex { get; set; }
    }

    [Serializable]
    public class C2S_ReqCombatRoomActivityInfo : C2S_MessageBase
    {
    }


    [Serializable]
    public class C2S_ReqPlayerData : C2S_MessageBase
    {

    }


    [Serializable]
    public class C2S_ReqPlayerRunData : C2S_MessageBase
    {

    }


    [Serializable]
    public class C2S_ReqRewards : C2S_MessageBase
    {
        public RewardInfo[] RewardsInfo { get; set; }
    }
}