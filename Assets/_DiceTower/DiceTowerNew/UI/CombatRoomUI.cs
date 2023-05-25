using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew {
    public class CombatRoomUI : CombatUIBase
    {
        [SerializeField] protected Transform[] _enemiesGrid;

        public void SetEnemiesPosition(IEnumerable<EnemyBase> enemies) {
            var enemiesToUse = enemies?.Take(_enemiesGrid.Length)?.ToArray();

            for (var i = 0; i < enemiesToUse.Length; i++) {
                var enemyParent = _enemiesGrid[i];
                var enemy = enemiesToUse[i];

                enemyParent.DestroyChildrenImmediate();
                enemy.transform.SetParent(enemyParent, true);
                enemy.transform.localPosition = Vector3.zero;

                enemy.SetStartingScale();
            }
        }

        /// <summary>Modify the enemy scale of the enemy received</summary>
        /// <param name="enemyBase">The enemy who scale will be modified</param>
        /// <param name="isIncreasing">Is is true increase the scale by a percetange, if not, set as default</param>
        public void ModifyEnemyScale(EnemyBase enemyBase, bool isIncreasing) 
        {
            enemyBase.ModifyScale(isIncreasing);
        }
    }
}
