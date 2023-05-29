using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
        // TODO
        public List<object> Prizes { get; set; }
    }

    [Serializable]
    public class TrapRoomData : IRoomBaseData
    {

    }

    [Serializable]
    public abstract class CombatDataBase : IRoomBaseData
    {
        public abstract int DiceCount { get; }
    }

    [Serializable]
    public class CombatRoomData : CombatDataBase
    {
        public EnemyRaceType[] Enemies { get; set; } //=> _enemiesRaceType;
        public override int DiceCount => Enemies?.Length ?? 0;
    }


    [Serializable]
    public class PVPRoomData : CombatDataBase
    {
        public HumanEnemyData PVPPlayerData { get; set; }

        public override int DiceCount => 3;
    }

    [Serializable]
    public class ActivityResult // this contains valuable info about the outcome of the room (winning/losing, etc.. :)
    {
        public bool IsPlayerWin { get; set; }
        public RewardInfo[] Rewards { get; set; }
    }

    public class TreasureRoomActivityResult : ActivityResult
    {
        public string Label { get; set; }
        public Sprite Icon { get; set; }
        public RewardInfo RewardWon { get; set; }
    }

    [Serializable]
    public class RunResult : ActivityResult
    {
        public int TotalCoins { get; set; }
        public int TotalEnemiesBeaten { get; set; }
    }

    [Serializable]
    public class CombatRoomResult : ActivityResult
    {
        public int TotalCoins { get; set; }
        public int TotalLife { get; set; }
        public int LostCoins { get; set; }
        public int CoinsObtained { get; set; }
        public int EnemiesBeaten { get; set; }
        public int RoomStartingLife { get; set; }
        public int RoomStartingCoins { get; set; }
        public Bet Bet { get; set; }

        public CombatRoomResult()
        {
        }
    }

    [Serializable]
    public class BossRoomResult : CombatRoomResult
    {

    }

    public enum RewardType
    {
        None,
        Equipment,
        Currency
    }

    public class RewardInfo
    {
    }

    public class EquipmentReward : RewardInfo
    {
        public EquipmentType Type { get; set; }
        public AbstractEnum Value { get; set; }
        public int Level { get; set; }
        public List<Die> Dices { get; set; }
        public Effect Effect { get; set; }
        public EquipmentReward()
        {
            Dices = new List<Die>();
        }
        public bool IsEquip { get; set; } = false;
    }

    public class CurrencyReward : RewardInfo
    {
        public CurrencyType Type { get; set; }
        public int Amount { get; set; }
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

    public enum Effect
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
    public class Bet
    {
        public int InitialBet { get; set; }
        public bool IsBetDoubled { get; set; }

        public int GetBet => IsBetDoubled ? InitialBet * 2 : InitialBet;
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
        public PairCompare PairCompare { get; set; }
        [JsonIgnore] public abstract bool IsWin { get; }
    }

    [Serializable]
    public class PairCompareThreshold : PairCompareResultBase
    {
        public PairCompareResultType Result { get; set; }
        [JsonIgnore] public override bool IsWin => ((int)Result) <= 0;
    }


    #region EnemyData

    // This is the base class of any type of enemy, even a boss
    [Serializable]
    public abstract class EnemyBaseData : ICloneable
    {
        public bool IsCompanion { get; set; }
        public virtual int Power { get; set; } = 0;
        public virtual int Life { get; set; } = 1;
        public virtual int ConcealmentLevel { get; set; } = 1;

        [JsonIgnore] public bool IsAlive { get; set; } = true;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    /// <summary>
    /// Class used for each enemy that don't share caracteristics with other enemies. This class is used for PVP enemies
    /// </summary>
    [Serializable]
    public class HumanEnemyData : EnemyBaseData
    {
        public string ID { get; set; }
        public string DisplayName { get; set; }
        public HeroType EnemyType { get; set; }
        public Equipment[] Equipments { get; set; }

        public override int Life => 8;
    }

    [Serializable]
    public abstract class NonHumanEnemyData : EnemyBaseData
    {
        public abstract Effect Weaknesses { get; protected set; }
        public abstract EnemyRaceType Race { get; }
        [JsonIgnore] public int EnemyIndex { get; set; } = -1;
    }

    [Serializable]
    public abstract class ThresholdEnemyData : NonHumanEnemyData
    {
        public int MinThreshold { get; set; } = 1;
        public int MaxThreshold { get; set; } = 3;

        [JsonIgnore] public int CurrentThreshold { get; set; } = 0;

    }

    public abstract class DiceEnemyData : NonHumanEnemyData
    {
        public abstract int[] DiceValues { get; }
    }




    [Serializable]
    public class GoblinEnemyData : ThresholdEnemyData
    {
        public override int ConcealmentLevel { get; set; } = 4;


        public override EnemyRaceType Race => EnemyRaceType.Goblin;
        public override Effect Weaknesses { get; protected set; } = Effect.Poison;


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

    // One will be choosed depending the bet level index.
    public class EnemyBetUpdagradeRulesBase {
        private List<EnemyBaseData> _enemyDataByBetIndexLevel;
        public int Count => _enemyDataByBetIndexLevel.Count;

        public EnemyBetUpdagradeRulesBase() {
            _enemyDataByBetIndexLevel = new List<EnemyBaseData>();
        }

        /// <summary>Returns the index where the data was placed</summary>
        public int Add(EnemyBaseData data) {
            _enemyDataByBetIndexLevel.Add(data);

            return _enemyDataByBetIndexLevel.Count - 1;
        }

        /// <summary>Count starts from zero, ex: if player increase the bet by three, the right index is 2</summary>
        /// <returns></returns>
        public EnemyBaseData GetEnemyDataByBetIndex(int index) {
            if (_enemyDataByBetIndexLevel.Count > index) {
                return _enemyDataByBetIndexLevel[index];
            } else if (_enemyDataByBetIndexLevel.Count > 0) {
                return _enemyDataByBetIndexLevel[0];
            }

            throw new Exception("Doesn't contain any enemy data");
        }
    }

    #endregion EnemyData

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
        public int RoomStartingLife { get; set; }
        public int RoomStartingCoins { get; set; }
        public int RoundStartLife { get; set; }
        public int Life { get; set; }
        public Bet Bet { get; set; }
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
        Sword,
        Helmet,
        Armor,
        Gloves,
        Belt,
        Boots
    }

    public enum SwordEquipment
    {
        Default,
        MasterSword,
    }

    public enum HelmetEquipment
    {
        Default,
        PoisonousHelmet
    }

    public enum ArmorEquipment
    {
        Default,
        DiamondArmor,
    }

    public enum GlovesEquipment
    {
        Default,
        WoodGloves,
    }

    public enum BeltEquipment
    {
        Default,
        IronBelt,
    }

    public enum BootsEquipment
    {
        Default,
        FlyingBoots,
    }


    public enum PlayerResources
    {
        Default,

    }

    [Serializable]
    public class Equipment
    {
        public EquipmentType EquipmentType { get; set; }
        public AbstractEnum EquipValue { get; set; } // Set the actual equioment enum (sword, helmet, boots etc..)
        public int Level { get; set; } = 1;
        public List<Die> Dices { get; set; }
        public Effect Effect { get; set; }
        public Equipment()
        {
            Dices = new List<Die>();
        }
    }

    [Serializable]
    public struct AbstractEnum
    {
        [JsonProperty] public int EnumValue { get; set; }

        // The name of the enum selected
        [JsonProperty] public string Name { get; set; }

        public static implicit operator AbstractEnum(Enum enumValue)
        {
            return new AbstractEnum()
            {
                Name = Enum.GetName(enumValue.GetType(), enumValue),
                EnumValue = (int)Convert.ChangeType(enumValue, enumValue.GetTypeCode())
            };
        }

        public static implicit operator AbstractEnum(int value)
        {
            return new AbstractEnum()
            {
                Name = String.Empty,
                EnumValue = value
            };
        }

        public static implicit operator int(AbstractEnum enumValue)
        {
            return enumValue.EnumValue;
        }

        public static implicit operator string(AbstractEnum enumValue)
        {
            return enumValue.Name;
        }

        public override string ToString()
        {
            return $"[{Name}: {EnumValue}]";
        }
    }


    [SerializeField]
    public class EquipmentUpgradeCost
    {
        public List<(CurrencyType, int)> Currencies { get; set; }
        public int MaxUpgrades { get; set; } = 5;

        // TODO: set the proper resource base class
        public List<int> Resources { get; set; }

        public EquipmentUpgradeCost()
        {
            Resources = new List<int>();
            Currencies = new List<(CurrencyType, int)>();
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
        [JsonProperty] private Dictionary<EquipmentType, AbstractEnum> _bodyEquipment;

        public PlayerEquipment()
        {
            _bodyEquipment = new Dictionary<EquipmentType, AbstractEnum>();
        }

        public void SetEquipment(EquipmentType type, AbstractEnum equipment, int level = 0)
        {
            if (!_bodyEquipment.ContainsKey(type))
            {
                _bodyEquipment.Add(type, equipment);
            }
            else
            {
                _bodyEquipment[type] = equipment;
            }
        }

        public int GetEquipment(EquipmentType type)
        {
            return _bodyEquipment[type];
        }

        public int GetEquipment(int index)
        {
            return _bodyEquipment.Values.ElementAt(index);
        }

        public KeyValuePair<EquipmentType, AbstractEnum>[] GetAllEquipment()
        {
            return _bodyEquipment.ToArray();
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
        Boss,
        PVP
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