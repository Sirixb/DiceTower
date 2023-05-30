using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace DiceTowerNew {
    public class PVPRoomUI : CombatUIBase 
    {
        [SerializeField] protected TMP_Text _enemyName;
        [SerializeField] protected Transform _enemyParent;

        public HumanEnemy InstantiateEnemy(PVPRoomData roomData) 
        {
            _enemyParent.DestroyChildrenImmediate();
            _enemyName.text = roomData.PVPPlayerData.DisplayName;

            return PoolManager.Spawn<HumanEnemy>(
                PoolType.EnemyPool,
                Consts.IDs.GetHumanEnemy2DAssetBundleID(roomData.PVPPlayerData.EnemyType),
                _enemyParent.transform.position,
                _enemyParent);
        }
    }
}
