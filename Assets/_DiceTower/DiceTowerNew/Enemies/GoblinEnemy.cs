using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class GoblinEnemy : EnemyBase
    {
        [SerializeField] private EnemyUIControl _uiControl;

        protected override void Init(EnemyBaseData data, Action<EnemyBase> OnPairing)
        {
            var dat = data as GoblinEnemyData;

            dat.CurrentThreshold = UnityEngine.Random.Range(dat.MinThreshold, dat.MaxThreshold + 1);

            _uiControl.SetThresholdAmount(dat.CurrentThreshold);

            _uiControl.OnPairingAction = () => OnPairing(this);

        }
        
        public override void InteractionEnabled(bool enabled)
        {
            _uiControl.EnabledButton(enabled);
        }

        public override void OnGameStarted()
        {

        }

        public override void OnBetIncreased()
        {

        }
    }
}
