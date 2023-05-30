using System;

namespace DiceTowerNew
{
    public class HumanEnemyUIControl : EnemyUIControl
    {
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);
            _elementParent?.DestroyChildren();

            var data = enemy.EnemyData as HumanEnemyData;
            for (int i = 0; i < data.EquipmentsToUse.Count; i++)
            {
                SpawnDie(OnSelectDie, 0, new DiePairInfo(i, null));
            }
        }
    }
}
