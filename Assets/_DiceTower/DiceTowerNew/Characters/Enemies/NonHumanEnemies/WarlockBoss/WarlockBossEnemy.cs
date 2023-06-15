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
            ChangeDieValues();
        }
        public override void OnPairingFinish()
        {
            ChangeDieValues();
        }

        private void ChangeDieValues()
        {
            var data = (EnemyData as WarlockBossEnemyData);
            var uiControl = (EnemyUIControl as WarlockBossEnemyUIControl);


            var value = UnityEngine.Random.Range(0, 2);

            var isEven = value == 0;

            CompType = isEven ? ComparisonType.Even : ComparisonType.Odd;

            // Change enemy color here.
            uiControl.ChangeColor(CompType);

            data.CurrentGroupIndex = value;
        }

        public override void OnBetIncreased()
        {
            Debug.Log("Warlock Bet increased");

            EnemyUIControl.OnBetIncreased();
        }
    }
}
