using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
 

    public class RoomData 
    {
        
    }

    public class RoomBaseData
    {

    }

    public class CombatRoomData : RoomBaseData 
    {
        public List<string> EnemiesID { get; set; }

    }

    public class EnemyConfigBase 
    {
        public int Bet { get; set; }
    }

    public enum Status
    {
        None,
        Poison,
        Electricity,

    }

    public enum EnemyFightingStyle 
    {
        Dice,
        Threshold,
        DiceNumberEvenness // Take damage depending if the paired dice is even or odd
    }

    // This is the base class of any type of enemy, even a boss
    public abstract class EnemyBaseData 
    {
        //public bool IsCompanion { get; set; }
        public EnemyRaceType Race { get; protected set; }
        public Status Weaknesses { get; protected set; }
        public EnemyFightingStyle FightingStyle { get; protected set; }
        public int Power { get; set; }
        public int Life { get; protected set; } = 1;
        public int ConcealmentLevel { get; protected set; } = 1;
        public EnemyUpdagradeRules UpgradeRules { get; set; }
    }

    public class EnemyUpdagradeRules
    {

    }

    public class GoblinEnemyData : EnemyBaseData
    {
        public int MyProperty { get; set; }
    }

    public enum EnemyRaceType
    {
        Null,
        Globin,

    }

    public class NPCRoomData : RoomBaseData
    {

    }

    public enum HeroType
    {
        Warrior,
        Wizard,
        Thief
    }

    public class HeroData
    {

    }

    
    //public class 

}
