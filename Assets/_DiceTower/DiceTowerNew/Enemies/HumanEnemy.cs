using System;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>Enemy variant that will be used only in enemies of type monster</summary>
    public class HumanEnemy : EnemyBase
    {
        [field: SerializeField] public HeroType Type { get; protected set; }

        public override void InteractionEnabled(bool enabled) {
            throw new NotImplementedException();
        }

        public override void OnBetIncreased() {
            throw new NotImplementedException();
        }

        protected override void Init(EnemyBaseData data, Action<EnemyBase> OnPairing) {
            throw new NotImplementedException();
        }
    }
}