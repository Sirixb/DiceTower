using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class WarlockBossEnemy : NonHumanEnemy
    {
        private int _turn = 0;
        private bool _isEven;
        private const int _maxTurnsToChange = 1;

        protected override void Init(EnemyBaseData data)
        {
            _isEven = UnityEngine.Random.Range(0, 2) == 0;

            ChangeDieValues();
        }

        public override void OnPairingFinish()
        {
            if(_turn == _maxTurnsToChange)
            {
                _turn = 0;
                ChangeDieValues();
            }

            _turn++;
        }

        private void ChangeDieValues()
        {
            var data = (EnemyData as WarlockBossEnemyData);
            var uiControl = (EnemyUIControl as WarlockBossEnemyUIControl);


            data.CompType = _isEven ? ComparisonType.Even : ComparisonType.Odd;

            // Change enemy color here.
            uiControl.ChangeColor(data.CompType);

            var color = _isEven ? Color.red: new Color(0.4f, 0.4f, 0.4f, 1.0f);

            for (int i = 0; i < uiControl.DieCount; i++)
            {
                uiControl.GetDieUI(i).SetDieColor(color);
                uiControl.GetDieUI(i).SetDieTextColor(Color.white);
            }

            data.CurrentGroupIndex = _isEven ? 0: 1;

            _isEven = !_isEven;
        }

        public override void OnBetIncreased()
        {
            Debug.Log("Warlock Bet increased");
            
            EnemyUIControl.OnBetIncreased();
        }
    }
}
