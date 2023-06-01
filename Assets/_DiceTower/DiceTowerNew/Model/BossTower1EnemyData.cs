using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class WarlockBossEnemyData : NonHumanEnemyData, IDiceEnemyData
    {
        public override int Life => 15;
        public override int PlayerCoinsToBet => 4;
        public override EnemyRaceType Race => EnemyRaceType.Boss;

        public int[][] DiceValues { get; }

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
    }
}
