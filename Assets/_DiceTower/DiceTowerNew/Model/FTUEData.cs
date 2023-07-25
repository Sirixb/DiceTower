using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class DialogueData
    {
        public string[] Texts { get; set; }
    }

    [Serializable]
    public class FTUEData
    {
        public ActivityFTUEBaseData[] ActivitiesData { get; set; }
    }

    public class IntroFTUEData : ActivityFTUEBaseData
    {

    }

    public class PVPFTUEData : ActivityFTUEBaseData
    {

    }

    public class BossFTUEData : ActivityFTUEBaseData
    {

    }

    public class UpgradeFTUEData : ActivityFTUEBaseData
    {

    }

    public class TreasureFTUEData : ActivityFTUEBaseData
    {

    }

    public class CombatFTUEData : ActivityFTUEBaseData
    {

    }

    public class RandomEncounterFTUEData: ActivityFTUEBaseData
    {

    }

    public class BattleFTUEData : ActivityFTUEBaseData
    {
        public NonHumanEnemyData[] Enemies { get; set; }
    }
}
