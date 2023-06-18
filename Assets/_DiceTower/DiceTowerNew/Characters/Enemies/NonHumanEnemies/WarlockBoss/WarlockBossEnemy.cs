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
            var uiControl = EnemyUIControl as WarlockBossEnemyUIControl;

            Debug.Log("Weackness " + EnemyData.Weakness);
            for (int i = 0; i < uiControl.DieCount; i++)
            {
                uiControl.GetDieUI(i).SetDieColor(Utils.GetDieEffectColor(EnemyData.Weakness));
                //uiControl.GetDieUI(i).SetDieTextColor(Color.white);
            }
        }

        public void ChangeDieValues(ComparisonType compType)
        {
            var data = EnemyData as WarlockBossEnemyData;
            var uiControl = EnemyUIControl as WarlockBossEnemyUIControl;

            // Change enemy color here.
            uiControl.ChangeEnemyColor(compType);

            //var color = compType == ComparisonType.Even ? Color.red : new Color(0.4f, 0.4f, 0.4f, 1.0f);


            data.CurrentGroupIndex = compType == ComparisonType.Even ? 0 : 1;
        }

        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }
    }
}
