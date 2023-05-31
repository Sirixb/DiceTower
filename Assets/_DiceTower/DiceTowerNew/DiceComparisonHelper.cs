using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public struct DiceComparisonResult
    {
        public bool IsPlayerWin { get; set; }
        public int Difference { get; set; }
    }

    public static class DiceComparisonHelper
    {
        public static DiceComparisonResult CompareGoblin(GoblinEnemyData data, Die playerDie)
        {
            var result = data.GetDiceAndThresholdValue(0, 0) - playerDie.DieValue;

            return new DiceComparisonResult()
            {
                IsPlayerWin = result <= 0,
                Difference = Mathf.Abs(result ?? 0)
            };
        }
    }
}
