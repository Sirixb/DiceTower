using DiceTower.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceTowerNew
{
    public interface IRoomBaseData { }

    [Serializable]
    public class NPCRoomData : IRoomBaseData
    {

    }

    [Serializable]
    public class BossRoomData : IRoomBaseData
    {

    }

    [Serializable]
    public class TreasureRoomData : IRoomBaseData
    {

    }

    [Serializable]
    public class TrapRoomData : IRoomBaseData
    {

    }

    [Serializable]
    public class CombatRoomData : IRoomBaseData
    {
        private List<EnemyRaceType> _enemiesRaceType;
        public List<EnemyRaceType> Enemies { get; set; } //=> _enemiesRaceType;

        public CombatRoomData(List<EnemyRaceType> enemyData)
        {
            _enemiesRaceType = enemyData;
        }

        public CombatRoomData()
        {
            _enemiesRaceType = new List<EnemyRaceType>();
        }
    }

    [Serializable]
    public class ActivityResult // this contains valuable info about the outcome of the room (winning/losing, etc.. :)
    {
        public bool IsPlayerWin { get; set; }
    }

    public class TreasureRoomActivityResult : ActivityResult
    {
        public EquipmentType EquipmentWon { get; set; }
    }

    public class RunActityResultInfo : ActivityResult
    {
        public PlayerRunData RunData { get; set; }
    }

    public class CombatRoomResult : ActivityResult
    {
        public int TotalCoins { get; set; }
        public int TotalLife { get; set; }
        public int LostCoins { get; set; }
        public int CoinsObtained { get; set; }
        public int EnemiesBeaten { get; set; }
        public int PlayerMaxLife { get; set; } = -1;
        public List<RewardInfo> Rewards { get; set; }

        public CombatRoomResult()
        {
            Rewards = new List<RewardInfo>();
        }
    }

    public class BossRoomResult : CombatRoomResult
    {

    }

    public class RoomActivityInfo
    {

    }

    public class CombatRoomActivityInfo : RoomActivityInfo
    {
        public int EnemiesCount { get; set; }
    }

    public enum RewardType
    {
        None,
        Equipment,
        Currency
    }

    public struct RewardInfo
    {
        public RewardType Type { get; set; }
        public int EnumValue { get; set; } // will be use to query enums.
    }

    public class Reward
    {
        public int ID { get; set; }
        public RewardType Type { get; set; }
    }

    [Serializable]
    public struct Die
    {
        public int DieValue { get; set; }
        public bool IsCritic { get; set; }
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

    public enum ComparisonType
    {
        Threshold,
        Evenness,
    }

    [Serializable]
    public class PairCompare
    {
        // Maybe will be more safe to use the die index instead of the actual value
        public int PlayerValue { get; set; } = int.MaxValue;
        public int PlayerDieIndex { get; set; } = int.MaxValue;

        // Maybe will be more secure to use the enemy index instead of the actual value
        public int EnemyValue { get; set; } = int.MaxValue;
        public int EnemyIndex { get; set; } = int.MaxValue;
        public ComparisonType CompType { get; set; }

        [JsonIgnore]
        public bool IsValid => PlayerValue != int.MaxValue && PlayerDieIndex != int.MaxValue &&
                                            EnemyValue != int.MaxValue && EnemyIndex != int.MaxValue;
    }

    public enum PairCompareResultType
    {
        Greater = -1,
        /// <summary>The player got the same value as the enemy</summary>
        Equal = 0,
        /// <summary>The player got a smaller value than enemy</summary>
        Less = 1,
        /// <summary>The player got a higher value than enemy</summary>
    }

    [Serializable]
    public abstract class PairCompareResultBase
    {
        /// <summary>This value is always positive.</summary>
        public int Difference { get; set; }
        public int EnemyIndex { get; set; }
        [JsonIgnore] public abstract bool IsWin { get; }
    }

    [Serializable]
    public class PairCompareThreshold : PairCompareResultBase
    {
        public PairCompareResultType Result { get; set; }
        [JsonIgnore] public override bool IsWin => ((int)Result) <= 0;
    }


    //public enum EnemyFightingStyle 
    //{
    //    Dice,
    //    Threshold,
    //    DiceNumberEvenness // Take damage depending if the paired dice is even or odd
    //}

    // This is the base class of any type of enemy, even a boss
    [Serializable]
    public abstract class EnemyBaseData : ICloneable
    {
        public bool IsCompanion { get; set; }
        public abstract EnemyRaceType Race { get; }
        public abstract Status Weaknesses { get; protected set; }
        //public EnemyFightingStyle FightingStyle { get; set; }
        public virtual int Power { get; set; } = 0;
        public virtual int Life { get; set; } = 1;
        public virtual int ConcealmentLevel { get; set; } = 1;

        [JsonIgnore] public int EnemyIndex { get; set; } = -1;
        [JsonIgnore] public bool IsAlive { get; set; } = true;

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
            if (_enemyDataByBetIndexLevel.Count > index)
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


    [Serializable]
    public class GoblinEnemyData : EnemyBaseData
    {
        public int MinThreshold { get; set; } = 2;
        public int MaxThreshold { get; set; } = 4;
        public override int ConcealmentLevel { get; set; } = 4;

        [JsonIgnore] public int CurrentThreshold { get; set; } = 0;

        public override EnemyRaceType Race => EnemyRaceType.Goblin;
        public override Status Weaknesses { get; protected set; } = Status.Poison;


        //public static GoblinEnemyData operator+(GoblinEnemyData a, GoblinEnemyData b)
        //{
        //    // TODO
        //    return new GoblinEnemyData()
        //    {
        //        MinThreshold = a.MinThreshold + b.MinThreshold, 
        //        MaxThreshold = a.MaxThreshold + b.MaxThreshold,


        //    };
        //}
    }


    public enum EnemyRaceType
    {
        Null,
        Goblin,
        Rat

    }


    public enum HeroType
    {
        Warrior,
        Wizard,
        Thief
    }

    public class HeroData
    {
        public HeroType Hero { get; set; }

    }

    [Serializable]
    public class PlayerData : ICloneable
    {
        public HeroData Hero { get; set; }
        public int Coins { get; set; }
        public int Life { get; set; }
        public int Intuition { get; set; }
        public PlayerEquipment Equipment { get; set; }
        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    public class PlayerRunData : ICloneable
    {
        public bool IsRunWin { get; set; }

        public int TotalCoins { get; set; }
        public int LostCoins { get; set; }
        public int TotalEnemiesBeaten { get; set; }
        public bool BossBeaten { get; set; }
        public int Life { get; set; }
        public PlayerEquipment Equipment { get; set; }
        public List<RewardInfo> RewardsObtained { get; set; }
        public List<PlayerResources> Resources { get; set; }


        public PlayerRunData()
        {
            RewardsObtained = new List<RewardInfo>();
            Resources = new List<PlayerResources>();
            Equipment = new PlayerEquipment();
        }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    public enum SetType
    {
        None,
        OnePair,
        TwoPairs,
        ThreeOfAKind,
        FourOfAKind,
        FullHouse,
        SmallStraight,
        LargeStraight,
        Yahtzee,
        Chance
    }

    // this enum should be splited between body parts instead.
    public enum EquipmentType
    {
        Default,

        // Armor

        // Boots

        // Head
        PoisonusHelmet
        // 
    }

    public enum PlayerResources
    {
        Default,

    }

    public enum HeadEquipment
    {

    }
    public enum FeetEquipment
    {

    }


    public enum BodyPart
    {
        Head,
        Shoulders,
        Hips,
        Hands,
        Legs,
        Feets
    }

    [Serializable]
    public class Equipment
    {
        public EquipmentType EquipmentType { get; set; }
        public int Level { get; set; }
        public List<Die> Dices { get; set; }
        public Status Status { get; set; }

        public Equipment()
        {
            Dices = new List<Die>();
        }
    }

    //public class EquipmentEnhancements
    //{
    //    public int Life { get; set; }
    //    public int Intuition { get; set; }
    //    public List<int> DieValues { get; }
    //    public Status Status { get; set; } // The effect that contains this equipment

    //    public EquipmentEnhancements()
    //    {
    //        DieValues = new List<int>();
    //    }
    //}

    [Serializable]
    public class PlayerEquipment : ICloneable
    {
        private Dictionary<BodyPart, EquipmentType> _bodyEquipment;

        public PlayerEquipment()
        {
            _bodyEquipment = new Dictionary<BodyPart, EquipmentType>();
        }

        public void SetEquipment(BodyPart bodyPart, EquipmentType equipment, int level = 0)
        {
            if (!_bodyEquipment.ContainsKey(bodyPart))
            {
                _bodyEquipment.Add(bodyPart, equipment);
            }
            else
            {
                _bodyEquipment[bodyPart] = equipment;
            }
        }

        public EquipmentType GetEquipment(BodyPart bodyPart)
        {
            return _bodyEquipment[bodyPart];
        }

        public EquipmentType GetEquipment(int index)
        {
            return _bodyEquipment.Values.ElementAt(index);
        }

        public EquipmentType[] GetAllEquipment()
        {
            return _bodyEquipment.Values.ToArray();
        }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    public enum RoomType
    {
        Combat,
        Treasure,
        NPC,
        Trap,
        Boss
    }

    [Serializable]
    public struct FloorInfo
    {
        public int FloorIndex { get; set; }
        public int RoomIndex { get; set; }
    }

    [Serializable]
    public class TowerInfo
    {
        public int CurrentFloor { get; set; }
        public int TowerID { get; set; }
        public TowerFloorInfo[] Floors { get; set; }
    }

    [Serializable]
    public class TowerFloorInfo
    {
        public RoomType[] RoomTypes { get; set; }
    }
}