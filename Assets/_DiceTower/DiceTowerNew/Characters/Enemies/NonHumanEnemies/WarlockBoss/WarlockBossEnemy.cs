using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class WarlockBossEnemy : NonHumanEnemy
    {
        protected override void Init(EnemyBaseData data)
        {

        }

        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }
    }
}
