using System;
using UnityEngine;

namespace DiceTowerNew
{
    public class GoblinEnemyArcherUIControl : NonHumanEnemyUIControl
    {
        protected EnemyDieUI _goblinDie;
        IEnemyBase enemy;
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            this.enemy = enemy;
            var goblinData = enemy.EnemyData as GoblinArcherEnemyData;

            for (int i = 0; i < goblinData.GetDiceAndThresholdBaseCount(); i++)
            {
                SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, null));
            }
        }

        public override void OnBetIncreased() 
        {
            //var goblinData = Enemy.EnemyData as GoblinArcherEnemyData;
            //_goblinDie?.SetValue(goblinData?.GetDiceAndThresholdValue(0)?.ToString() ?? "?");
        }
    }
}
