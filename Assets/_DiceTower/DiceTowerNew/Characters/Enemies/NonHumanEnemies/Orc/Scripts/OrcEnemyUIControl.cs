using System;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class OrcEnemyUIControl : NonHumanEnemyUIControl
    {
        protected EnemyDieUI _orcDie;
        IEnemyBase enemy;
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

            this.enemy = enemy;
            var orcData = enemy.EnemyData as OrcEnemyData;

            //for (int i = 0; i < orcData.GetDiceAndThresholdBaseCount(); i++)
            //{
            //    SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, orcData.EquipmentsToUse?[i]?.CurrentValue));
            //}
        }

        public override void OnBetIncreased() 
        {
            var orcData = Enemy.EnemyData as IDiceEnemyData;
            foreach (var item in orcData.EquipmentsToUse)
            {
                var valuesText = orcData?.GetDiceAndThresholdValue(item.DiceAndThresholdIndex)?.ToString() ?? "?";
                Dice3DInstances
                    ?.FirstOrDefault(x => x.DieIndex == item.DiceAndThresholdIndex)
                    ?.UpdateDesireFace(valuesText);
            }
        }
    }
}
