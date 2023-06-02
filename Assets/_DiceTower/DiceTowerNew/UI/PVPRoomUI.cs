using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace DiceTowerNew {
    public class PVPRoomUI : CombatUIBase 
    {
        [SerializeField] protected TMP_Text _enemyName;
        [SerializeField] protected Transform _enemyParent;
        [SerializeField] protected Transform _noStealFeedback;
        [SerializeField] protected NemesisPopUp _nemesisPopUp;
        [SerializeField] protected LifeStatUI _nemesisLifeStatUI;

        private void Start()
        {
             _nemesisLifeStatUI.gameObject.SetActive(false);
            _noStealFeedback.gameObject.SetActive(false);
        }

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

        public override void RevealEnemiesDice(IEnemyBase[] enemies, IDiceEnemyData[] diceEnemyDatas)
        {
            if (enemies is not null and { Length: > 0 } && diceEnemyDatas is not null and { Length: > 0 })
            {
                enemies[0].EnemyUIControl.RevealEnemyDice(diceEnemyDatas[0]);
            }
            else 
            {
                Debug.LogWarning($"<color=red>The enemy which we tried to reveal theirs dice is null or their data is empty</color>");
            }
        }

        public override void HideEnemiesDice(IEnemyBase[] enemies, IDiceEnemyData[] diceEnemyDatas)
        {
            if (enemies is not null and { Length: > 0 } && diceEnemyDatas is not null and { Length: > 0 })
            {
                enemies[0].EnemyUIControl.HideEnemyDice(diceEnemyDatas[0]);
            }
            else
            {
                Debug.LogWarning($"<color=red>The enemy which we tried to reveal theirs dice is null or their data is empty</color>");
            }
        }

        public void ShowNemesisPopUp(HumanEnemyData nemesisData, Bet bet, GameAssetsManager gameAssetsManager, Action onFight, Action onSteal)
        {
            _nemesisPopUp.Show(nemesisData, bet, PoolManager, gameAssetsManager, onFight, onSteal);
        }

        public void SetNemesisLifeValue(int value, int? initialLife = null)
        {
            // If is the first time that the life is set, show the life bar
            if (initialLife.HasValue)
            {
                _nemesisLifeStatUI.gameObject.SetActive(true);
            }
            _nemesisLifeStatUI.SetLifeValue(value, initialLife);
        }

        /// <summary>Modify the outline status of the enemy received</summary>
        /// <param name="enemyBase">The enemy who outline will be modified</param>
        /// <param name="damageFeedback">Is is true active the outline</param>
        public void SetEnemyDamageFeedback(IEnemyBase enemyBase, int life, string damageFeedback)
        {
            enemyBase.ShowDamageFeedback(damageFeedback);
            SetNemesisLifeValue(life);
        }

        
    }
}
