using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class BossTower1EnemyData : NonHumanEnemyData, IDiceEnemyData
    {
        public override int Life => 15;
        public override int PlayerCoinsToBet => 4;
        public override EnemyRaceType Race => EnemyRaceType.BossTower1;

        public int[][] DiceValues { get; }

        public BossTower1EnemyData(int enemyIndex) : base(enemyIndex)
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
