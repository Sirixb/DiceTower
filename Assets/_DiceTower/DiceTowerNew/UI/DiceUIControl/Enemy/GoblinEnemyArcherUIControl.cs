using System;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class GoblinEnemyArcherUIControl : NonHumanEnemyUIControl
    {
        // COMMENTED BECAUSE THE GAME USE ONLY 3D DICE
        protected EnemyDieUI _goblinDie;
        //IEnemyBase enemy;
        //public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        //{
        //    base.Configure(enemy, pool, OnSelectDie);

        //    // COMMENTED BECAUSE THE GAME USE ONLY 3D DICE
        //    //var goblinData = enemy.EnemyData as GoblinArcherEnemyData;
        //    //for (int i = 0; i < goblinData.GetDiceAndThresholdBaseCount(); i++)
        //    //{
        //    //    SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, goblinData.EquipmentsToUse?[i]?.CurrentValue));
        //    //}
        //}
        
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<Dice3D, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            // COMMENTED BECAUSE THE GAME USE ONLY 3D DICE
            //var goblinData = enemy.EnemyData as GoblinArcherEnemyData;
            //for (int i = 0; i < goblinData.GetDiceAndThresholdBaseCount(); i++)
            //{
            //    SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, goblinData.EquipmentsToUse?[i]?.CurrentValue));
            //}
        }

        public override void OnBetIncreased() 
        {
            var goblinData = Enemy.EnemyData as GoblinArcherEnemyData;
            var valuesText = goblinData?.GetDiceAndThresholdValue(0)?.ToString() ?? "?";
            //_goblinDie?.SetValue(goblinData?.GetDiceAndThresholdValue(0)?.ToString() ?? "?");

            Dice3DInstances?.FirstOrDefault()?.UpdateDesireFace(valuesText);
        }
    }
}
