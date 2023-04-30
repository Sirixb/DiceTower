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

    public abstract class EnemyBaseData 
    {
        //public bool IsCompanion { get; set; }
        public EnemyType Type { get; protected set; }
        public int Life { get; protected set; } = 1;
        public Status Weakness { get; protected set; }
        public int ConcealmentLevel { get; protected set; } = 1;
        public EnemyUpdagradeRules UpgradeRules { get; set; }
    }

    public class EnemyUpdagradeRules
    {

    }

    public class GlobinEnemyData : EnemyBaseData
    {
        public int MyProperty { get; set; }
    }

    public enum EnemyType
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
