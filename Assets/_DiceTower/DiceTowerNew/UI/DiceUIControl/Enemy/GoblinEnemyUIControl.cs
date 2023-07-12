using System;
using System.Linq;

namespace DiceTowerNew
{
    public class GoblinEnemyUIControl : NonHumanEnemyUIControl
    {
        // COMMENTED BECAUSE THE GAME USE ONLY 3D DICE
        //protected EnemyDieUI _goblinDie;
        //public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        //{
        //    base.Configure(enemy, pool, OnSelectDie);

        //    // COMMENTED BECAUSE THE GAME USE ONLY 3D DICE
        //    //var goblinData = enemy.EnemyData as GoblinEnemyData;
        //    //_goblinDie = SpawnDieAndThreshold(
        //    //    OnSelectDie, 
        //    //    goblinData.EnemyIndex,
        //    //    new DiePairInfo(goblinData.EquipmentsToUse[0].DiceAndThresholdIndex, goblinData.GetDiceAndThresholdValue(0)));
        //}
        
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<Dice3D, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            // COMMENTED BECAUSE THE GAME USE ONLY 3D DICE
            //var goblinData = enemy.EnemyData as GoblinEnemyData;
            //_goblinDie = SpawnDieAndThreshold(
            //    OnSelectDie, 
            //    goblinData.EnemyIndex,
            //    new DiePairInfo(goblinData.EquipmentsToUse[0].DiceAndThresholdIndex, goblinData.GetDiceAndThresholdValue(0)));
        }

        public override void OnBetIncreased() 
        {
            var goblinData = Enemy.EnemyData as GoblinEnemyData;
            var valuesText = goblinData?.GetDiceAndThresholdValue(0)?.ToString() ?? "?";

            // COMMENTED BECAUSE THE GAME USE ONLY 3D DICE
            //_goblinDie?.SetValue(valuesText);
            Dice3DInstances?.FirstOrDefault()?.UpdateDesireFace(valuesText);
        }
    }
}
