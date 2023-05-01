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
        public static DiceComparisonResult CompareGoblin(GoblinEnemyData data, int playerDieValue)
        {
            var result = data.CurrentThreshold - playerDieValue;

            return new DiceComparisonResult()
            {
                IsPlayerWin = result <= 0,
                Difference = Mathf.Abs(result)
            };
        }    
    }
}
