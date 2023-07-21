using System.Collections;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class BossRoomUI : CombatUIBase
    {
        [SerializeField] protected TMPro.TMP_Text _enemyName;
        [SerializeField] protected Transform _enemyParent;

        [SerializeField] private Transform[] _companionsParent;

        //[SerializeField] protected NemesisPopUp _nemesisPopUp;
        [SerializeField] protected LifeStatUI _bossHealthBar;
        [SerializeField] private TextMeshProUGUI _bossStateText;
        [SerializeField] private RectTransform _bossStateContainer;

        [SerializeField, TextArea] private string _redAuraText;
        [SerializeField, TextArea] private string _blackAuraText;

        private void Start()
        {
            //_bossHealthBar.gameObject.SetActive(false);
        }

        private void Update()
        {

        }

        public void ChangeState(ComparisonType state)
        {
            if (state == ComparisonType.Even)
            {
                _bossStateText.text = _redAuraText;
            }
            else if (state == ComparisonType.Odd)
            {
                _bossStateText.text = _blackAuraText;
            }

            var scale = _bossStateContainer.transform.localScale;

            StartCoroutine(Animation());

            IEnumerator Animation()
            {
                var t = 0f;

                while (t < 1.0f)
                {
                    t += Time.deltaTime * 2;

                    _bossStateContainer.transform.localScale = Vector3.one * Mathf.Sin(Mathf.Pow(t, 3) * 2);

                    yield return null;
                }
            }
        }

        public NonHumanEnemy InstantiateEnemy(BossRoomBaseData roomData)
        {
            _enemyParent.DestroyChildrenImmediate();
            _enemyName.text = "Orcs Boss";

            return PoolManager.Spawn<WarlockBossEnemy>(PoolType.EnemyPool,
                Consts.IDs.GetNonHumanEnemy2DAssetBundleID(roomData.BossRace),
                _enemyParent.transform.position,
                _enemyParent);
        }

        public NonHumanEnemy[] InstantiateCompanions(BossRoomBaseData roomData)
        {
            var boss = roomData.Boss;

            if (boss.EnemyCompanions != null && boss.EnemyCompanions.Length > 0)
            {
                var length = boss.EnemyCompanions.Length;

                var companions = new NonHumanEnemy[length];

                for (int i = 0; i < length; i++)
                {
                    var enemyRace = boss.EnemyCompanions[i];

                    var parent = _companionsParent[i];

                    if (enemyRace == EnemyRaceType.Goblin)
                    {
                        companions[i] = PoolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, Consts.IDs.GetNonHumanEnemy2DAssetBundleID(enemyRace),
                                                       parent.transform.position,
                                                       parent);
                    }
                    else if (enemyRace == EnemyRaceType.GoblinArcher)
                    {
                        companions[i] = PoolManager.Spawn<GoblinEnemyArcher>(PoolType.EnemyPool, Consts.IDs.GetNonHumanEnemy2DAssetBundleID(enemyRace),
                                                       parent.transform.position,
                                                       parent);
                    }
                    else
                    {
                        Debug.LogError($"Enemy companion race '{enemyRace}' is not implemented!");
                        continue;
                    }
                    companions[i]?.StateMachineController.SetAndPlayAnimation(StateMachineAnimationType.Idle);
                }

                return companions;
            }

            return null;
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

        public void SetBossLifeValue(int value, int? initialLife = null)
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
        public void SetEnemyDamageFeedback(IEnemyBase enemyBase, int life, string damageFeedback, bool isAttackMissed = false)
        {
            if (enemyBase is WarlockBossEnemy)
            {
                (enemyBase as WarlockBossEnemy).ChangeTextMaterial(isAttackMissed);
                SetBossLifeValue(life);
            }

            enemyBase.ShowDamageFeedback(damageFeedback);
        }
    }
}
