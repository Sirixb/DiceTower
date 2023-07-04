using System;
using System.Linq;

namespace DiceTowerNew
{
    public class HumanEnemyUIControl : EnemyUIControl
    {
        //private Action<EnemyDieUI, int, DiePairInfo> _onSelectDie;
        private Action<Dice3D, int, DiePairInfo> _onSelectDie;

        //public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        //{
        //    base.Configure(enemy, pool, OnSelectDie);
        //    _onSelectDie = OnSelectDie;
        //}
        
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<Dice3D, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);
            _onSelectDie = OnSelectDie;
        }

        public void SpawnNemesisDice()
        {
            //var data = Enemy.EnemyData as HumanEnemyData;
            //for (int i = 0; i < data.GetDiceAndThresholdBaseCount(); i++)
            //{
            //    SpawnDieAndThreshold(_onSelectDie, 0, new DiePairInfo(i, data.EquipmentsToUse?[i]?.CurrentValue));
            //}
        }
          

        /// <summary>
        /// When the bet is increased do nothing. The UI will be modified when the dice is paired
        /// </summary>
        public override void OnBetIncreased()
        {
            var humanData = Enemy.EnemyData as IDiceEnemyData;
            foreach (var item in humanData.EquipmentsToUse)
            {
                var valuesText = humanData?.GetDiceAndThresholdValue(item.DiceAndThresholdIndex)?.ToString() ?? "?";
                Dice3DInstances
                    ?.FirstOrDefault(x => x.DieIndex == item.DiceAndThresholdIndex)
                    ?.UpdateDesireFace(valuesText);
            }
        }
    }
}
