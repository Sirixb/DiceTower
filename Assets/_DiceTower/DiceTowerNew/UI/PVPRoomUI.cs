using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew {
    public class PVPRoomUI : CombatUIBase 
    {
        [SerializeField] protected Transform _enemyParent;
        public void SetEnemyPosition(EnemyBase enemy) 
        {
            _enemyParent.DestroyChildrenImmediate();
            enemy.transform.SetParent(_enemyParent, true);
            enemy.transform.localPosition = Vector3.zero;

            enemy.SetStartingScale();
        }
    }
}
