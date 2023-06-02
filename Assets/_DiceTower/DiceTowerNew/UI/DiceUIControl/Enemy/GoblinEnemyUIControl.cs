using System;

namespace DiceTowerNew
{
    public class GoblinEnemyUIControl : NonHumanEnemyUIControl
    {
        protected EnemyDieUI _goblinDie;
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            var goblinData = enemy.EnemyData as GoblinEnemyData;
            _goblinDie = SpawnDieAndThreshold(
                OnSelectDie, 
                goblinData.EnemyIndex,
                new DiePairInfo(goblinData.Thresholds[0].DiceAndThresholdIndex, goblinData.GetDiceAndThresholdValue(0, 0)));
        }

        public override void OnBetIncreased() 
        {
            var goblinData = Enemy.EnemyData as GoblinEnemyData;
            _goblinDie?.SetValue(goblinData?.GetDiceAndThresholdValue(0, 0)?.ToString() ?? "?");
        }
    }
}
