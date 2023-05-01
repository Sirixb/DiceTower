using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class C2S_MessageBase { }

    public class C2S_DiceRoll : C2S_MessageBase
    {
        // How much dice in total (is the same as enemies alive)
        public int DiceCount { get; set; }

        // The current equipment the player is using.
        public PlayerEquipment Equipment { get; set; }
        
    }
}
