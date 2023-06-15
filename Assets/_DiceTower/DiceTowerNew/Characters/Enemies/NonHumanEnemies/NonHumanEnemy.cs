using System;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>Enemy variant that will be used only in enemies of type monster</summary>
    public abstract class NonHumanEnemy : EnemyBase<NonHumanEnemyData, NonHumanEnemyUIControl>
    {
        [field: SerializeField] public EnemyRaceType Type { get; protected set; }
        [field: SerializeField] public override NonHumanEnemyUIControl EnemyUIControl { get; set; }
        public ComparisonType CompType { get; set; }
        /// <summary>Register the enemy scale once was instantiated and set its parent and position</summary>
        public void SetStartingScale() 
        {
            EnemyUIControl.SetStartingScale();
        }

        /// <summary>Modify the enemy transform scale using DoTween. Its default scale is multiplied by increase percentage</summary>
        /// <param name="isIncreasing">If is increasing or setting as default</param>
        public void ModifyScale(bool isIncreasing) 
        {
            EnemyUIControl.ModifyScale(isIncreasing);
        }
    }
}