using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class WarlockBossEnemy : NonHumanEnemy
    {
        protected override void Init(EnemyBaseData data)
        {

        }

        public override void OnBetIncreased()
        {
            Debug.Log("Warlock Bet increased");

            EnemyUIControl.OnBetIncreased();
        }
    }
}
