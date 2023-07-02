using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public abstract class BossEnemyBaseData : NonHumanEnemyData, IDiceEnemyData
    {
        protected BossEnemyBaseData(int enemyIndex) : base(enemyIndex)
        {
        }
        public EnemyRaceType[] EnemyCompanions { get; set; }

        public virtual int DamageDiffIncreaseAmount { get; } = 0;

        public EnemyEquipment[] BaseEquipments { get; set; }
        public abstract List<EnemyEquipment> EquipmentsToUse { get; set; }

        public abstract int EquipmentsToUseQuantity { get; }
        public int CompanionsInvoked { get; set; }

        public override IDiceAndThresholdEnemy[] EnemyDiceAndThresholds => EquipmentsToUse?.Select(x => x as IDiceAndThresholdEnemy)?.ToArray();


        public override abstract int? GetDiceAndThresholdValue(int diceAndThresholdIndex);
        public abstract void OnRevealDice();
    }

    [Serializable]
    public class WarlockBossEnemyData : BossEnemyBaseData
    {
        private int _startingLife = 15;
        private int _damageDiffIncreaseAmount = 1;

        public int TurnsLeftToChangeCompType { get; set; } = 2;
        public override int StartingLife => _startingLife;
        public override EnemyRaceType Race => EnemyRaceType.WarlockBoss;
        public ComparisonType CompType { get; set; }


        public override bool AreDiceAbleToBeDestroy => false;

        public override int OnDoubleBetDiceValueToAdd => 2;

        public override List<EnemyEquipment> EquipmentsToUse { get; set; }
        public override int DamageDiffIncreaseAmount => _damageDiffIncreaseAmount;
        public override int EquipmentsToUseQuantity => 3;
        public int CurrentGroupIndex { get; set; } = 0;
        
        public WarlockBossEnemyData() : base(0)
        {
            var dice1 = new Die[6]
            {
                new Die { DieValue = 2 },
                new Die { DieValue = 2 },
                new Die { DieValue = 2 },
                new Die { DieValue = 4 },
                new Die { DieValue = 4 },
                new Die { DieValue = 4 },
            };

            var dice2 = new Die[6]
            {
                new Die { DieValue = 3 },
                new Die { DieValue = 3 },
                new Die { DieValue = 3 },
                new Die { DieValue = 5 },
                new Die { DieValue = 5 },
                new Die { DieValue = 5 },
            };

            BaseEquipments = new EnemyEquipment[]
            {
                new EnemyEquipment(0) { Dices = dice1 },
                new EnemyEquipment(1) { Dices = dice2 },
                new EnemyEquipment(2) { Dices = dice1 }
            };

            EquipmentsToUse = BaseEquipments.ToList();

            EnemyCompanions = new EnemyRaceType[2]
            {
                 EnemyRaceType.Goblin, // TODO: a rat instead
                 EnemyRaceType.Goblin, // TODO: a rat instead
            };

            Weakness = Effect.Electricity;
        }

        public override int GetDiceAndThresholdBaseCount()
        {
            return EquipmentsToUseQuantity;
        }
     
        public void ShuffleDice()
        {

        }

        public override int? GetDiceAndThresholdValue(int diceAndThresholdIndex)
        {
            //var dices = EquipmentsToUse[CurrentGroupIndex].Dices;

            //return dices[diceAndThresholdIndex].DieValue;
            return EquipmentsToUse?.ElementAtOrDefault(diceAndThresholdIndex)?.CurrentValue;
        }

        public override void OnDoubleBet()
        {
            base.OnDoubleBet();
            _startingLife += 5;
            _damageDiffIncreaseAmount += 1;
            Life = _startingLife;
            CompanionsInvoked += EnemyCompanions.Length;

            //for (int i = 0; i < EquipmentsToUse.Count; i++)
            //{
            //    for (int j = 0; j < EquipmentsToUse[i].Dices.Length; j++)
            //    {
            //        var dice = EquipmentsToUse[i].Dices[j];
            //        dice.DieValue += 2;

            //        EquipmentsToUse[i].Dices[j] = dice;
            //    }
            //}
        }

        public override void OnRevealDice()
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
                    var randomIndex = random.Next(0, item.Dices.Length);
                    var randomDie = item.Dices[randomIndex];

                    enemyEquipment.SetValue(randomDie.DieValue + CurrentDiceValueToAddOnDoubleBet, randomIndex);
                }
            }
        }
    }
}
