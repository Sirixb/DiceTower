using System;
using UnityEngine;

namespace DiceTowerNew {
    public interface IEnemyBase
    {
        public void Init(EnemyBaseData data, Action<EnemyBase> OnPairing, Camera camera);
    }
}