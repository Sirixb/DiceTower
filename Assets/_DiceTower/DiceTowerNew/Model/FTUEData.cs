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
        public DialogueData Dialogue { get; set; }
    }

    public class BattleFTUEData : ActivityFTUEBaseData
    {
        public NonHumanEnemyData[] Enemies { get; set; }
    }
}
