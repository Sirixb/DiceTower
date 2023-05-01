using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class C2S_MessageBase { }

    [Serializable]
    public class C2S_ReqDiceRoll : C2S_MessageBase
    {
        // How much dice in total (is the same as enemies alive)
        public int DiceCount { get; set; }

        // The current equipment the player is using.
        public PlayerEquipment Equipment { get; set; }
        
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
}
