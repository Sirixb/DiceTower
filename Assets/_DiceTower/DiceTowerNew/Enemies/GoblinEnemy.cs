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
            _uiControl.OnPairingAction = () => OnPairing(this);
        }

        public override void OnGameStarted()
        {

        }

        public override void OnBetIncreased()
        {

        }
    }
}
