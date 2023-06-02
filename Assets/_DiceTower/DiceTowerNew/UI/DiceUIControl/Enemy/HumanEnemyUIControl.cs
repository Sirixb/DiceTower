using System;
using static UnityEngine.EventSystems.EventTrigger;

namespace DiceTowerNew
{
    public class HumanEnemyUIControl : EnemyUIControl
    {
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            var data = enemy.EnemyData as HumanEnemyData;
            for (int i = 0; i < data.GetDiceAndThresholdBaseCount(); i++)
            {
                SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, null));
            }
        }

        /// <summary>
        /// When the bet is increased do nothing. The UI will be modified when the dice is paired
        /// </summary>
        public override void OnBetIncreased(){}
    }
}
