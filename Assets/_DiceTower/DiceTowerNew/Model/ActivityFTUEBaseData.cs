using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public enum GameArea
    {
        Home,
        UpdateHome,
        UpdateEquipment,
        CombatRoom,
        TreasureRoom,
        PVPRoom,
        NPCRoom,
        TowerSelection,
        LevelSelection,
        BossRoom,
        UpgradeScreen
    }

    public class ActivityFTUEBaseData
    {
        public GameArea TriggerArea { get; set; }
        public DialogueData Dialogue { get; set; }
    }
}
