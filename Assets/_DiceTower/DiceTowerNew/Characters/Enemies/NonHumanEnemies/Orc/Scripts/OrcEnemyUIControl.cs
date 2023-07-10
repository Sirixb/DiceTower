using System;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class OrcEnemyUIControl : NonHumanEnemyUIControl
    {
        protected EnemyDieUI _orcDie;
        //public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        //{
        //    base.Configure(enemy, pool, OnSelectDie);

        //    this.enemy = enemy;
        //    var orcData = enemy.EnemyData as OrcEnemyData;

        //    for (int i = 0; i < orcData.GetDiceAndThresholdBaseCount(); i++)
        //    {
        //        SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, orcData.EquipmentsToUse?[i]?.CurrentValue));
        //    }
        //}
        
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<Dice3D, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            //this.enemy = enemy;
            //var orcData = enemy.EnemyData as OrcEnemyData;

            //for (int i = 0; i < orcData.GetDiceAndThresholdBaseCount(); i++)
            //{
            //    SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, orcData.EquipmentsToUse?[i]?.CurrentValue));
            //}
        }

        public override void OnBetIncreased() 
        {
            var orcData = Enemy.EnemyData as OrcEnemyData;
            var valuesText = orcData?.GetDiceAndThresholdValue(0)?.ToString() ?? "?";
            //_goblinDie?.SetValue(goblinData?.GetDiceAndThresholdValue(0)?.ToString() ?? "?");

            Dice3DInstances[0].UpdateDesireFace(valuesText);
        }
    }
}
