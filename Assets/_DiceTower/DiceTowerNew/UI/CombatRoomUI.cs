using System;
using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatRoomUI : CombatUIBase
    {
        [SerializeField] protected Transform[] _enemiesGrid;

        public List<NonHumanEnemy> InstantiateEnemies(CombatRoomData roomData)
        {
            var enemiesToUse = new List<NonHumanEnemy>();

            for (var i = 0; i < roomData.Enemies.Length; i++)
            {
                var enemyParent = _enemiesGrid[i];
                enemyParent.DestroyChildrenImmediate();

                // Instantiate the enemy using the Spawn method of the PoolManager
                var enemy = PoolManager.Spawn<NonHumanEnemy>
                (
                    PoolType.EnemyPool,
                    Consts.IDs.GetNonHumanEnemy2DAssetBundleID(roomData.Enemies[i].Race),
                    enemyParent.transform.position,
                    enemyParent
                );

                enemy?.SetStartingScale();
                enemiesToUse?.Add(enemy);
            }
            return enemiesToUse;
        }

        /// <summary>Modify the enemy scale of the enemy received</summary>
        /// <param name="enemyBase">The enemy who scale will be modified</param>
        /// <param name="isIncreasing">Is is true increase the scale by a percetange, if not, set as default</param>
        public void ModifyEnemyScale(NonHumanEnemy enemyBase, bool isIncreasing) 
        {
            enemyBase.ModifyScale(isIncreasing);
        }
    }
}
