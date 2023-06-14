using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class WarlockBossEnemyData : NonHumanEnemyData, IDiceEnemyData
    {
        public override int StartingLife => 15;
        //public override int PlayerCoinsToBet => 4;
        public override EnemyRaceType Race => EnemyRaceType.WarlockBoss;


        public override bool AreDiceAbleToBeDestroy => throw new NotImplementedException();

        public List<EnemyEquipment> EquipmentsToUse { get; set; }

        public int EquipmentsToUseQuantity => throw new NotImplementedException();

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

        public int? GetDiceAndThresholdValue(int diceAndThresholdIndex, int groupIndex = 0)
        {
            return EquipmentsToUse[groupIndex].Dices[diceAndThresholdIndex].DieValue;
        }

        public override void OnDoubleBet()
        {
            UnityEngine.Debug.LogError("Warlock double bet options");
        }

        public void OnRevealDice()
        {

        }
    }
}
