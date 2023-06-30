using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace DiceTowerNew
{
    /// <summary>
    /// NOTE: this class is very extensive, it should be split into smaller classes
    /// Is important to keep in mind that this class is serialized and deserialized, that's why the data will be structs at the end
    /// Because this class will be used by backend, is necessary use only basic libraries or defined in azure project .csproj
    /// Is important diferenciate between the TitleData (only game readonly data) and PlayerData (data that will be modified by the player)
    /// </summary>
    public interface IRoomBaseData { }

    [Serializable]
    public abstract class BossRoomBaseData : CombatBaseData
    {
        public virtual EnemyRaceType BossRace { get; set; }
        public BossEnemyBaseData Boss { get; set; }
        public NonHumanEnemyData[] CompanionsData { get; set; }
    }

    public struct EquipmentFace
	{
		public EquipmentType? EquipmentType { get; set; }
		public Die[] Dices { get; set; }
		public int RandomFacePosition { get; set; }
		public Die FaceValue{ get; set; }	
		public EntityDiceType EntityDiceType { get; set; }	
		public Effect Effect { get; set; }	
	}
	
	public enum EntityDiceType
	{
		Enemy,
		Player
	}

    [Serializable]
    public class WarlockBossRoomData : BossRoomBaseData
    {
        public override EnemyRaceType BossRace => EnemyRaceType.WarlockBoss;
        public override int CurrentDiceCount => 3 + Boss.CompanionsInvoked - CompanionsData.Count(x => !x.IsAlive);
        public override int StartingDiceCount => 3;
    }

    [Serializable]
    public class TreasureRoomData : IRoomBaseData
    {
        // TODO
        public List<object> Prizes { get; set; }
    }

    [Serializable]
    public class WheelPieceData
    {
        public RewardType RewardType { get; set; }
        public AbstractEnum RewardTypeInfo { get; set; }
        public AbstractEnum RewardValue { get; set; }

        public int Amount { get; set; }
        public float Chance { get; set; } = 100f;
    }

   
    [Serializable]
    public class TrapRoomData : IRoomBaseData
    {

    }

    [Serializable]
    public abstract class CombatBaseData : IRoomBaseData
    {
        public abstract int StartingDiceCount { get; }
        public abstract int CurrentDiceCount { get; }
    }

    [Serializable]
    public class CombatRoomData : CombatBaseData
    {
        public NonHumanEnemyData[] Enemies { get; set; }

        /// <summary>Contains the total dice count of the room, this is the sum of all the enemies dice count</summary>
        public override int CurrentDiceCount => Enemies
            ?.Where(x => x.IsAlive)
            ?.Sum(x => x.GetDiceAndThresholdBaseCount()) ?? 0;

        private int? _startingDiceCount;
        /// <summary>Contains a reference to the starting dice count, if null, the starting dice count will be the same as the total dice count.</summary>
        public override int StartingDiceCount { get => _startingDiceCount ?? CurrentDiceCount; }
    }


    [Serializable]
    public class PVPRoomData : CombatBaseData
    {
        public HumanEnemyData NemesisData { get; set; }
        public PVPPlayerDecision? PlayerDecision { get; set; }
        public PVPStealResultType? StealResultType { get; set; }
        public int? StealResultValue { get; set; }

        public override int StartingDiceCount => 3;
        public override int CurrentDiceCount => NemesisData.GetDiceAndThresholdBaseCount();
    }

    public enum PVPPlayerDecision
    {
        None = 0,
        Steal = 1,
        Fight = 2
    }

    [Serializable]
    public class ActivityResult // this contains valuable info about the outcome of the room (winning/losing, etc.. :)
    {
        /// <summary>The type of the activity result, this is used to determine if the player won or lost the room</summary>
        public ActivityResultType ActivityResultType { get; set; }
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
        public string Name { get; set; }
    }

    public class EquipmentReward : RewardInfo
    {
        public EquipmentType Type { get; set; }
        public AbstractEnum Value { get; set; }
        public int Level { get; set; }
        public Die[] Dices { get; set; }
        public Effect Effect { get; set; }
        public EquipmentReward()
        {
            Dices = new Die[6];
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

    /// <summary>The data that will be used for some enemies. Determine a value according a range</summary>
    [Serializable]
    public struct Threshold
    {
        public int Min { get; set; }
        public int Max { get; set; }

        public Threshold(int min, int max)
        {
            Min = min;
            Max = max;
        }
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
        Die,
        Even,
        Odd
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
        public int PlayerDieIndex { get; set; } = int.MaxValue;
        public int PlayerDieValue { get; set; } = int.MaxValue;

        // Maybe will be more secure to use the enemy index instead of the actual value
        public int EnemyIndex { get; set; } = int.MaxValue;
        public int EnemyDiceAndThresholdIndex { get; set; } = int.MaxValue;
        public int EnemyDiceAndThresholdValue { get; set; } = int.MaxValue;

        public bool IsSomeoneDead { get; set; }
        public ComparisonType CompType { get; set; }

        [JsonIgnore]
        public bool IsValid => PlayerDieValue != int.MaxValue && PlayerDieIndex != int.MaxValue &&
                                            /*EnemyDieValue != int.MaxValue && */EnemyIndex != int.MaxValue;
    }

    public class OrcPairCompare : PairCompare
    {
        public int SecondPlayerDieIndex { get; set; } = int.MaxValue;
        public int SecondPlayerDieValue { get; set; } = int.MaxValue;
    }

    public enum PairCompareResultType
    {
        Greater = -1,
        /// <summary>The player got the same value as the enemy</summary>
        Equal = 0,
        /// <summary>The player got a smaller value than enemy</summary>
        Less = 1
        /// <summary>The player got a higher value than enemy</summary>

    }

    [Serializable]
    public class LifePairing
    {
        public int StartingLife { get; set; }
        public int EndLife { get; set; }
        public int LifeOnCompare { get; set; }
    }

    [Serializable]
    public class PairCompareResult
    {
        /// <summary>This value is always positive.</summary>
        public int Difference { get; set; }
        public PairCompare PairCompare { get; set; }

        public LifePairing PlayerLifePairing { get; set; }
        public LifePairing EnemyLifePairing { get; set; }

        public PairCompareResultType Result { get; set; }
        [JsonIgnore] public virtual bool IsWin => ((int)Result) <= 0;
    }

    [Serializable]
    public class PairCompareNonHumanResult : PairCompareResult
    {
        public bool CanEnemyReceiveDamage { get; set; } = true;
        public int WeaknessAdvantage { get; set; }
    }
    
    /// <summary>
    /// <see cref="PairCompareResult"/> sub-class used to store the result of a pair compare between a player and a boss
    /// Actually, the properties are focused in Warlock boss, then it's possible that some properties are not used in other bosses (check if is necessary to create a new class for each boss)
    /// </summary>
    [Serializable]
    public class PairCompareBossResult : PairCompareNonHumanResult
    {
        public int EnemyDamageIncreaseAmount { get; set; }
    }
    
    [Serializable]
    public class PairCompareOrcResult : PairCompareNonHumanResult
    {
        public int EnemyDiceAndThresholdIndex { get; set; } = int.MaxValue;
        public int EnemyDiceAndThresholdValue { get; set; } = int.MaxValue;
    }

    #region EnemyData
    /// <summary>Used for all enemies. Allow to get the value of the enemy for a specific DiceAndThreshold</summary>
    public interface IDiceAndThresholdBaseEnemyData
    {
        public int EnemyIndex { get; }
        public IDiceAndThresholdEnemy[] EnemyDiceAndThresholds { get; }

        // The current bet value to add in each enemy die
        public int CurrentDiceValueToAddOnDoubleBet { get; }

        /// <summary>Get dice or threshold registered values </summary>
        /// <param name="diceAndThresholdIndex">The index of the dice or threshold to get the value</param>
        /// <returns></returns>
        public int? GetDiceAndThresholdValue(int diceAndThresholdIndex);
    }

    /// <summary>Interface used for enemies that have thresholds. Allow to get the value of the enemy for a specific DiceAndThreshold</summary>
    public interface IThresholdEnemyData : IDiceAndThresholdBaseEnemyData
    {
        public EnemyThreshold[] Thresholds { get; }

        /// <summary>
        /// Specialized function to get value of interface <see cref="IThresholdEnemyData"/><br></br><br></br>
        /// Method use for get override with custom data the default method of interface <see cref="IDiceAndThresholdBaseEnemyData.GetDiceAndThresholdValue(int)"/>
        /// </summary>
        /// <param name="thresholdIndex"></param>
        /// <returns></returns>
        public int? TryGetValue(int thresholdIndex)
        {
            return Thresholds.Length > thresholdIndex ? Thresholds[thresholdIndex].CurrentValue : null;
        }
    }

    /// <summary>Interface used for enemies that have dice. Allow to get the value of the enemy for a specific DiceAndThreshold</summary>
    public interface IDiceEnemyData : IDiceAndThresholdBaseEnemyData
    {
        public EnemyEquipment[] BaseEquipments { get; set; }
        public List<EnemyEquipment> EquipmentsToUse { get; set; }

        public int EquipmentsToUseQuantity { get; }
        public abstract void OnRevealDice();


        #region No-intuition implementation. This implementation is used because intuition is not implemented yet.
        public void ModifyDice(bool isDoublingBet)
        {
            OnRevealDice();
            if (isDoublingBet)
            {
                foreach (var item in EquipmentsToUse)
                {
                    var enemyEquipment = (item as IDiceAndThresholdEnemy);
                    enemyEquipment.SetValue(item.CurrentValue + CurrentDiceValueToAddOnDoubleBet);
                }
            }
        }
        #endregion No-intuition implementation.
    }

    /// <summary>Used for each DiceAndThreshold (<see cref="EnemyEquipment"/> or <see cref="EnemyThreshold"/>) of the enemy. Allow to get the value of the enemy for a specific DiceAndThreshold</summary>
    public interface IDiceAndThresholdEnemy
    {
        /// <summary>The value of the dice or threshold defined in the enemy</summary>
        public int CurrentValue { get; set; }

        /// <summary>The index of the dice or threshold in the enemy</summary>
        public int DiceAndThresholdIndex { get; }

        /// <summary>Function used to override externally the default value of <see cref="CurrentValue"/></summary>
        /// <param name="value">The new value of the <see cref="CurrentValue"/></param>
        public void SetValue(int value)
        {
            CurrentValue = value;
        }
    }

    /// <summary>Class used for enemies that have thresholds. Allow to get the value of the enemy for a specific DiceAndThreshold</summary>
    [Serializable]
    public class EnemyThreshold : IDiceAndThresholdEnemy
    {
        /// <summary>The starting range of the threshold</summary>
        public Threshold Threshold { get; }

        public int CurrentValue { get; set; }
        public int DiceAndThresholdIndex { get; }

        public EnemyThreshold(int diceAndThresholdIndex, Threshold threshold)
        {
            Threshold = threshold;

            CurrentValue = new Random().Next(Threshold.Min, Threshold.Max + 1);
            DiceAndThresholdIndex = diceAndThresholdIndex;
        }
    }

    /// <summary>Class used for enemies that have dice. Allow to get the value of the enemy for a specific DiceAndThreshold</summary>
    [Serializable]
    public class EnemyEquipment : Equipment, IDiceAndThresholdEnemy
    {
        public int CurrentValue { get; set; }
        public int DiceAndThresholdIndex { get; }

        public EnemyEquipment(int dieIndex)
        {
            DiceAndThresholdIndex = dieIndex;
        }
    }


    /// <summary>This is the base class of any type of enemy, even a boss</summary>
    [Serializable]
    public abstract class EnemyBaseData : ICloneable, IDiceAndThresholdBaseEnemyData
    {
        public int EnemyIndex { get; protected set; } = -1;
        public bool IsCompanion { get; set; }
        public int Life { get; set; }
        public virtual int Power { get; set; } = 0;
        public virtual int ConcealmentLevel { get; set; } = 1;

        public virtual int StartingLife { get; } = 1;
        public bool IsAlive { get; private set; }

        // Register the value to add in each enemy die in case of the bet was doubled
        public virtual int OnDoubleBetDiceValueToAdd => 1;

        // The current bet value to add in each enemy die
        public int CurrentDiceValueToAddOnDoubleBet { get; private set; }
        public Effect Weakness { get; set; }
        public abstract IDiceAndThresholdEnemy[] EnemyDiceAndThresholds { get; }

        public EnemyBaseData()
        {
            IsAlive = true;
            Life = StartingLife;
            CurrentDiceValueToAddOnDoubleBet = 0;
        }

        public object Clone()
        {
            return MemberwiseClone();
        }

        /// <summary>Function that is called when the enemy double bet</summary>
        public virtual void OnDoubleBet()
        {
            CurrentDiceValueToAddOnDoubleBet = OnDoubleBetDiceValueToAdd;
        }

        /// <summary> Get the base value registered for the number of dice available for the enemy</summary>
        public virtual int GetDiceAndThresholdBaseCount()
        {
            return 1;
        }

        /// <summary>Function used to determine if the enemy is alive or not</summary>
        public virtual void TryToKillEnemy()
        {
            IsAlive = false;
        }

        public abstract int? GetDiceAndThresholdValue(int diceAndThresholdIndex);
    }

    /// <summary>Class used for each enemy that don't share caracteristics with other enemies. This class is used for PVP enemies</summary>
    [Serializable]
    public class HumanEnemyData : EnemyBaseData, IDiceEnemyData
    {
        public string ID { get; set; }
        public string DisplayName { get; set; }
        public HeroType EnemyType { get; set; }
        public EnemyEquipment[] BaseEquipments { get; set; }
        public List<EnemyEquipment> EquipmentsToUse { get; set; }

        public override int StartingLife { get; } = 8;

        public int EquipmentsToUseQuantity { get; private set; }
        public override IDiceAndThresholdEnemy[] EnemyDiceAndThresholds => EquipmentsToUse?.Select(x => x as IDiceAndThresholdEnemy)?.ToArray();

        /// <summary>Contructor that set the enemy equipments and define the <see cref="EquipmentsToUseQuantity"/> based on the number of equipments to use"/></summary>
        /// <param name="equipmentToUseQuantity"></param>
        /// <param name="baseEquipments"></param>
        public HumanEnemyData(int equipmentToUseQuantity, EnemyEquipment[] baseEquipments)
        {
            EquipmentsToUseQuantity = equipmentToUseQuantity;
            BaseEquipments = baseEquipments;
        }

        public override int? GetDiceAndThresholdValue(int diceAndThresholdIndex)
        {
            return EquipmentsToUse?.ElementAtOrDefault(diceAndThresholdIndex)?.CurrentValue;
        }

        public override int GetDiceAndThresholdBaseCount()
        {
            return EquipmentsToUseQuantity;
        }

        public override void OnDoubleBet()
        {
            base.OnDoubleBet();
            Life += 6;
            ConcealmentLevel += 1;
            EquipmentsToUseQuantity += 1;
        }


        public void OnRevealDice()
        {
            // Add another die to the enemy
            if (BaseEquipments is not null and { Length: > 0 })
            {
                // Create a clone list (including entries) from equipment base array and modify its value on each dice revelation
                EquipmentsToUse = new List<EnemyEquipment>(BaseEquipments)
                    ?.Take(EquipmentsToUseQuantity)
                    ?.Select(x => (EnemyEquipment)x.Clone())
                    ?.ToList();

                // Set Die current value according the equipments that the enemy has
                var random = new Random();
                foreach (var item in EquipmentsToUse)
                {
                    var enemyEquipment = (item as IDiceAndThresholdEnemy);
                    var randomDie = item.Dices[random.Next(0, item.Dices.Length)];

                    enemyEquipment.SetValue(randomDie.DieValue + CurrentDiceValueToAddOnDoubleBet);
                }
            }
        }

    }

    /// <summary>Class used for each enemy that share caracteristics with other enemies. This class is used for PVE enemies</summary>
    [Serializable]
    public abstract class NonHumanEnemyData : EnemyBaseData
    {
        public abstract EnemyRaceType Race { get; }
        public int? DiceAndThresholdAvailableCount { get; protected set; }

        public abstract bool AreDiceAbleToBeDestroy { get; }

        public NonHumanEnemyData(int enemyIndex) : base()
        {
            EnemyIndex = enemyIndex;
        }

        /// <summary>Function that subtract 1 to the number of dice available for the enemy</summary>
        public void DestroyDie()
        {
            DiceAndThresholdAvailableCount -= 1;
        }
    }

    /// <summary>Specific class for the Goblin enemy</summary>
    [Serializable]
    public class GoblinEnemyData : NonHumanEnemyData, IThresholdEnemyData
    {
        public override int ConcealmentLevel { get; set; } = 4;
        public override EnemyRaceType Race => EnemyRaceType.Goblin;
        public EnemyThreshold[] Thresholds { get; }

        public override bool AreDiceAbleToBeDestroy => true;
        public override IDiceAndThresholdEnemy[] EnemyDiceAndThresholds => Thresholds?.Select(x => x as IDiceAndThresholdEnemy)?.ToArray();

        public GoblinEnemyData(int enemyIndex) : base(enemyIndex)
        {
            Thresholds = new EnemyThreshold[]
            {
                new EnemyThreshold(0, new Threshold(1,3))
            };

            DiceAndThresholdAvailableCount = GetDiceAndThresholdBaseCount();
        }

        public override int? GetDiceAndThresholdValue(int diceAndThresholdIndex)
        {
            return (this as IThresholdEnemyData).TryGetValue(diceAndThresholdIndex);
        }

        public override void OnDoubleBet()
        {
            base.OnDoubleBet();

            // Add 2 to each threshold value
            Array.ForEach(Thresholds, x => (x as IDiceAndThresholdEnemy).SetValue(x.CurrentValue + 2));
        }
    }

    /// <summary>Specific class for the Goblin enemy</summary>
    [Serializable]
    public class GoblinArcherEnemyData : NonHumanEnemyData, IDiceEnemyData
    {
        public override int ConcealmentLevel { get; set; } = 4;
        public override EnemyRaceType Race => EnemyRaceType.GoblinArcher;
        public EnemyThreshold[] Thresholds { get; }

        public override bool AreDiceAbleToBeDestroy => true;

        public EnemyEquipment[] BaseEquipments { get; set; }
        public List<EnemyEquipment> EquipmentsToUse { get; set; }
        public override IDiceAndThresholdEnemy[] EnemyDiceAndThresholds => EquipmentsToUse?.Select(x => x as IDiceAndThresholdEnemy)?.ToArray();
        public int EquipmentsToUseQuantity => 1;
        public override int OnDoubleBetDiceValueToAdd => 2;

        public GoblinArcherEnemyData(int enemyIndex) : base(enemyIndex)
        {
            var dice1 = new Die[6]
            {
                new Die { DieValue = 0 },
                new Die { DieValue = 1 },
                new Die { DieValue = 2 },
                new Die { DieValue = 3 },
                new Die { DieValue = 4 },
                new Die { DieValue = 5 },
            };

            BaseEquipments = new EnemyEquipment[]
            {
                new EnemyEquipment(0) { Dices = dice1 },
            };

            EquipmentsToUse = BaseEquipments.ToList();

            Weakness = Effect.Electricity;
        }

        public override int GetDiceAndThresholdBaseCount()
        {
            return EquipmentsToUseQuantity;
        }

        public override void OnDoubleBet()
        {
            base.OnDoubleBet();
            //for (int i = 0; i < EquipmentsToUse.Count; i++)
            //{
            //    for (int j = 0; j < EquipmentsToUse[i].Dices.Length; j++)
            //    {
            //        var dice = EquipmentsToUse[i].Dices[j];
            //        dice.DieValue += 1;

            //        EquipmentsToUse[i].Dices[j] = dice;
            //    }
            //}
        }

        void IDiceEnemyData.OnRevealDice()
        {
            if (EquipmentsToUse is not null and { Count: > 0 })
            {
                // Create a clone list (including entries) from equipment base array and modify its value on each dice revelation
                EquipmentsToUse = new List<EnemyEquipment>(EquipmentsToUse)
                    ?.Take(EquipmentsToUseQuantity)
                    ?.Select(x => (EnemyEquipment)x.Clone())
                    ?.ToList();

                // Set Die current value according the equipments that the enemy has
                var random = new Random();
                foreach (var item in EquipmentsToUse)
                {
                    var enemyEquipment = (item as IDiceAndThresholdEnemy);
                    var randomDie = item.Dices[random.Next(0, item.Dices.Length)];

                    enemyEquipment.SetValue(randomDie.DieValue + CurrentDiceValueToAddOnDoubleBet);
                }
            }
        }

        public override int? GetDiceAndThresholdValue(int diceAndThresholdIndex)
        {
            return EquipmentsToUse?.ElementAtOrDefault(diceAndThresholdIndex)?.CurrentValue;
        }
    }

    public class OrcEnemyData : NonHumanEnemyData, IDiceEnemyData
    {
        public override int ConcealmentLevel { get; set; } = 4;
        public override EnemyRaceType Race => EnemyRaceType.Orc;
        public EnemyThreshold[] Thresholds { get; }

        public override bool AreDiceAbleToBeDestroy => true;

        public EnemyEquipment[] BaseEquipments { get; set; }
        public List<EnemyEquipment> EquipmentsToUse { get; set; }
        public override IDiceAndThresholdEnemy[] EnemyDiceAndThresholds => EquipmentsToUse?.Select(x => x as IDiceAndThresholdEnemy)?.ToArray();
        public int EquipmentsToUseQuantity => 1;

        public override int OnDoubleBetDiceValueToAdd => 3;

        public OrcEnemyData(int enemyIndex) : base(enemyIndex)
        {
            var dice1 = new Die[10]
            {
                new Die { DieValue = 1 },
                new Die { DieValue = 2 },
                new Die { DieValue = 3 },
                new Die { DieValue = 4 },
                new Die { DieValue = 5 },
                new Die { DieValue = 6 },
                new Die { DieValue = 7 },
                new Die { DieValue = 8 },
                new Die { DieValue = 9 },
                new Die { DieValue = 10 },
            };

            BaseEquipments = new EnemyEquipment[]
            {
                new EnemyEquipment(0) { Dices = dice1 },
            };

            EquipmentsToUse = BaseEquipments.ToList();

            Weakness = Effect.Curse;
        }

        public override int GetDiceAndThresholdBaseCount()
        {
            return 2;
        }

        public override void OnDoubleBet()
        {
            base.OnDoubleBet();
        }

        void IDiceEnemyData.OnRevealDice()
        {
            if (EquipmentsToUse is not null and { Count: > 0 })
            {
                // Create a clone list (including entries) from equipment base array and modify its value on each dice revelation
                EquipmentsToUse = new List<EnemyEquipment>(EquipmentsToUse)
                    ?.Take(EquipmentsToUseQuantity)
                    ?.Select(x => (EnemyEquipment)x.Clone())
                    ?.ToList();

                // Set Die current value according the equipments that the enemy has
                var random = new Random();
                foreach (var item in EquipmentsToUse)
                {
                    var enemyEquipment = (item as IDiceAndThresholdEnemy);
                    var randomDie = item.Dices[random.Next(0, item.Dices.Length)];

                    enemyEquipment.SetValue(randomDie.DieValue + CurrentDiceValueToAddOnDoubleBet);
                }
            }
        }

        public override int? GetDiceAndThresholdValue(int diceAndThresholdIndex)
        {
            return EquipmentsToUse?.ElementAtOrDefault(diceAndThresholdIndex)?.CurrentValue;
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

    #endregion EnemyData

    public enum EnemyRaceType
    {
        Null,
        Orc,
        Goblin,
        GoblinArcher,
        WarlockBoss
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

        public HeroType HeroType { get; set; }
        public Bet Bet { get; set; }
        public PlayerEquipment Equipment { get; set; }
        public List<RewardInfo> RewardsObtained { get; set; }
        public List<PlayerResources> Resources { get; set; }


        public PlayerRunData()
        {
            RewardsObtained = new List<RewardInfo>();
            Resources = new List<PlayerResources>();
            Equipment = new PlayerEquipment();
            HeroType = HeroType.Warrior;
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

    public enum PlayerResources
    {
        Default,

    }

    public enum ActivityResultType
    {
        None = 0,
        InProccess = 1,
        PlayerVictory = 2,
        PlayerLose = 3,
    }

    public enum PVPStealResultType
    {
        None = 0,
        NemesisStolen = 1,
        FailAndScape = 2,
        FailAndFight = 3,
    }

    [Serializable]
    public class Equipment : ICloneable
    {
        public EquipmentType EquipmentType { get; set; }
        public AbstractEnum EquipValue { get; set; } // Set the actual equioment enum (sword, helmet, boots etc..)
        [Obsolete("Should not be used here, but in the player data")]
        public int Level { get; set; } = 1;
        public Die[] Dices { get; set; }
        public Effect Effect { get; set; }

        public Equipment()
        {
            Dices = new Die[6];
        }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public struct AbstractEnum
    {
        [JsonProperty] public int EnumValue { get; set; }

        // The name of the enum value selected
        [JsonProperty] public string Name { get; set; }
        [JsonProperty] public string EnumTypeName { get; set; }

        public static implicit operator AbstractEnum(Enum enumValue)
        {
            return new AbstractEnum()
            {
                //Enum = enumValue,
                EnumTypeName = enumValue.GetType().Name,
                Name = Enum.GetName(enumValue.GetType(), enumValue),
                EnumValue = (int)Convert.ChangeType(enumValue, enumValue.GetTypeCode())
            };
        }

        public static implicit operator AbstractEnum(int value)
        {
            return new AbstractEnum()
            {
                Name = string.Empty,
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

        //public int GetEquipment(EquipmentType type)
        //{
        //    return _bodyEquipment[type];
        //}

        //public int GetEquipment(int index)
        //{
        //    return _bodyEquipment.Values.ElementAt(index);
        //}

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
        public TowerType Type { get; set; }
        public int CurrentFloor { get; set; }
        public int TowerID { get; set; }
        public TowerFloorInfo[] Floors { get; set; }
    }

    [Serializable]
    public class TowerBasicInfo
    {
        public TowerType Type { get; set; }
        public int Level { get; set; }
    }

    [Serializable]
    public class TowerLayout
    {
        //[JsonProperty] public TowerType Type { get; set; }
        [JsonProperty] public EnemyRaceType[] EnemiesRaces { get; set; }
        [JsonProperty] public EnemyRaceType Boss { get; set; }
    }

    public enum TowerType
    {
        Classic,
        Garden,
        RockAndFire
    }

    [Serializable]
    public class TowerFloorInfo
    {
        public RoomType[] RoomTypes { get; set; }
    }

    [Serializable]
    public class CombatActorSounds
    {
        public string[] GetHitSounds { get; set; }
        public string[] AttackSounds { get; set; }
        public string[] DeathSounds { get; set; }
    }
}