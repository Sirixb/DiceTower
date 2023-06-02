using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class WarlockBossEnemyData : NonHumanEnemyData, IDiceEnemyData
    {
        public override int StartingLife => 15;
        //public override int PlayerCoinsToBet => 4;
        public override EnemyRaceType Race => EnemyRaceType.Boss;

        [Obsolete]
        public int[][] DiceValues { get; }

        public override bool AreDiceAbleToBeDestroy => throw new NotImplementedException();

        public List<EnemyEquipment> EquipmentsToUse { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int EquipmentsToUseQuantity => throw new NotImplementedException();

        public WarlockBossEnemyData() : base(0)
        {
            DiceValues = new int[2][]
            {
                new int[6] { 2, 2, 2, 4, 4, 4 },
                new int[6] { 3, 3, 3, 5, 5, 5 },
            };
        }


        public override void OnDoubleBet()
        {

        }

        public int? GetDiceAndThresholdValue(int diceAndThresholdIndex, int groupIndex = 0)
        {
            return DiceValues[groupIndex][diceAndThresholdIndex];
        }

        public void OnRevealDice()
        {
            throw new NotImplementedException();
        }
    }
}
