using Doozy.Runtime.Reactor.Animators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class BossRoomUI : CombatUIBase
    {
        [SerializeField] protected TMPro.TMP_Text _enemyName;
        [SerializeField] protected Transform _enemyParent;


        //[SerializeField] protected NemesisPopUp _nemesisPopUp;
        [SerializeField] protected LifeStatUI _bossHealthBar;

        private void Start()
        {
            _bossHealthBar.gameObject.SetActive(false);
        }

        public NonHumanEnemy InstantiateEnemy(BossRoomBaseData roomData)
        {
            _enemyParent.DestroyChildrenImmediate();
            _enemyName.text = "Warlock Boss";

            return PoolManager.Spawn<WarlockBossEnemy>(PoolType.EnemyPool,
                Consts.IDs.GetNonHumanEnemy2DAssetBundleID(roomData.BossRace),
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

        //public void ShowNemesisPopUp(HumanEnemyData nemesisData, Bet bet, GameAssetsManager gameAssetsManager, Action<PVPPlayerDecision> onDeterminePlayerDecision)
        //{
        //    _nemesisPopUp.Show(
        //        nemesisData,
        //        bet,
        //        PoolManager,
        //        gameAssetsManager,
        //        onDeterminePlayerDecision);
        //}

        public void SetNemesisLifeValue(int value, int? initialLife = null)
        {
            // If is the first time that the life is set, show the life bar
            if (initialLife.HasValue)
            {
                _bossHealthBar.gameObject.SetActive(true);
            }
            _bossHealthBar.SetLifeValue(value, initialLife);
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
