using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class WarlockBossEnemyUIControl : NonHumanEnemyUIControl
    {
        private Action<EnemyDieUI, int, DiePairInfo> _onSelectDie;

        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            var data = Enemy.EnemyData as WarlockBossEnemyData;

            for (int i = 0; i < data.GetDiceAndThresholdBaseCount(); i++)
            {
                SpawnDieAndThreshold(_onSelectDie, 0, new DiePairInfo(i, null));
            }

            _onSelectDie = OnSelectDie;
        }

        public override void OnBetIncreased()
        {
        }
    }
}
