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

        public abstract List<EnemyEquipment> EquipmentsToUse { get; set; }

        public abstract int EquipmentsToUseQuantity { get; }

        public abstract int? GetDiceAndThresholdValue(int diceAndThresholdIndex);
        public abstract void OnRevealDice();
    }

    public class WarlockBossEnemyData : BossEnemyBaseData
    {
        public override int StartingLife => 15;
        //public override int PlayerCoinsToBet => 4;
        public override EnemyRaceType Race => EnemyRaceType.WarlockBoss;


        public override bool AreDiceAbleToBeDestroy => false;

        public override List<EnemyEquipment> EquipmentsToUse { get; set; }

        public override int EquipmentsToUseQuantity => 2;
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

            EquipmentsToUse = new List<EnemyEquipment>()
            {
                new EnemyEquipment(0) { Dices = dice1 },
                new EnemyEquipment(1) { Dices = dice2 },
            };
        }


        public override int GetDiceAndThresholdBaseCount()
        {
            return 3;
        }
     
        public override int? GetDiceAndThresholdValue(int diceAndThresholdIndex)
        {
            return EquipmentsToUse[CurrentGroupIndex].Dices[diceAndThresholdIndex].DieValue;
        }

        public override void OnDoubleBet()
        {
            UnityEngine.Debug.LogError("Warlock double bet options");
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
                    var randomDie = item.Dices[random.Next(0, item.Dices.Length)];

                    enemyEquipment.SetValue(randomDie.DieValue + CurrentDiceValueToAddOnDoubleBet);
                }
            }
        }
    }
}
