using PlayFab.MultiplayerModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    
    public class RoomBaseData
    {
    

    }

    public class NPCRoomData : RoomBaseData
    {

    }


    public class CombatRoomData : RoomBaseData 
    {
        private List<EnemyRaceType> _enemiesRaceType;
        public List<EnemyRaceType> Enemies => _enemiesRaceType;

        public CombatRoomData(List<EnemyRaceType> enemyData)
        {
            _enemiesRaceType = enemyData;
        }

        public CombatRoomData()
        {
            _enemiesRaceType = new List<EnemyRaceType>();
        }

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
        Curse,
        Ice,
        Fire

    }

    //public enum EnemyFightingStyle 
    //{
    //    Dice,
    //    Threshold,
    //    DiceNumberEvenness // Take damage depending if the paired dice is even or odd
    //}

    // This is the base class of any type of enemy, even a boss
    public abstract class EnemyBaseData : ICloneable
    {
        public bool IsCompanion { get; set; }
        public abstract EnemyRaceType Race { get; }
        public abstract Status Weaknesses { get; protected set; }
        //public EnemyFightingStyle FightingStyle { get; set; }
        public int Power { get; set; }
        public int Life { get; set; } = 1;
        public int ConcealmentLevel { get; set; } = 1;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    // One will be choosed depending the bet level index.
    public class EnemyBetUpdagradeRulesBase
    {
        private List<EnemyBaseData> _enemyDataByBetIndexLevel;
        public int Count => _enemyDataByBetIndexLevel.Count;

        public EnemyBetUpdagradeRulesBase()
        {
            _enemyDataByBetIndexLevel = new List<EnemyBaseData>();
        }

        /// <summary>Returns the index where the data was placed</summary>
        public int Add(EnemyBaseData data)
        {
            _enemyDataByBetIndexLevel.Add(data);

            return _enemyDataByBetIndexLevel.Count - 1;
        }

        /// <summary>Count starts from zero, ex: if player increase the bet by three, the right index is 2</summary>
        /// <returns></returns>
        public EnemyBaseData GetEnemyDataByBetIndex(int index)
        {
            if(_enemyDataByBetIndexLevel.Count > index)
            {
                return _enemyDataByBetIndexLevel[index];
            }
            else if (_enemyDataByBetIndexLevel.Count > 0)
            {
                return _enemyDataByBetIndexLevel[0];
            }

            throw new Exception("Doesn't contain any enemy data");
        }
    }

    public class GoblinEnemyData : EnemyBaseData
    {
        public int MinThreshold { get; set; } = 2;
        public int MaxThreshold { get; set; } = 4;

        public int CurrentThreshold { get; set; } = 0;

        public override EnemyRaceType Race => EnemyRaceType.Goblin;
        public override Status Weaknesses { get; protected set; } = Status.Poison;
    }

    public enum EnemyRaceType
    {
        Null,
        Goblin,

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
