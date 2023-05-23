using DG.Tweening;
using Doozy.Runtime.Reactor.Animators;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public class CombatRoomUI : RoomUIBase
    {
        [SerializeField] private PlayerStatsUI _statsUI;
        [SerializeField] private PlayerDiceUIControl _diceUI;
        [SerializeField] private BetUIControl _betController;
        [SerializeField] private CombatActivityResultUIControl _combatResult;
        [SerializeField] private UIAnimator _feedbackUIAnimator;


        [SerializeField] private DieUI dieFacingPrefab;
        [SerializeField] private Transform dieFacingParent;
        [SerializeField] private Transform diePlayerFacingParent, dieEnemyFacingParent;

        [field: SerializeField] public Transform HeroContainer { get; private set; }
        [SerializeField] private Transform[] _enemiesGrid;
        private Coroutine _waitForFeedbackEnds;

        public PlayerStatsUI StatsUI => _statsUI;
        public PlayerDiceUIControl DiceUI => _diceUI;
        public BetUIControl BetUIControl => _betController;
        public override IActivityResultUIControlBase ResultControl => _combatResult;

        public override void OnInitialize() 
        {
            _feedbackUIAnimator.gameObject.SetActive(false);
            dieFacingParent.gameObject.SetActive(false);
        }

        public void SetHeroPosition(UICharacterController characterController) 
        {
            HeroContainer.DestroyChildrenImmediate();

            characterController.transform.SetParent(HeroContainer.transform, true);
            characterController.transform.localPosition = Vector3.zero;
            characterController.transform.localScale = Vector3.one;
            
            var heroRectTransform = characterController.GetComponent<RectTransform>();

            heroRectTransform.anchorMin = Vector2.zero;
            heroRectTransform.anchorMax = Vector2.one;
            heroRectTransform.offsetMin = heroRectTransform.offsetMax = Vector2.zero;
        }
        
        public void SetEnemiesPosition(IEnumerable<EnemyBase> enemies) 
        {
            var enemiesToUse = enemies?.Take(_enemiesGrid.Length)?.ToArray();

            for (var i = 0; i < enemiesToUse.Length; i++) {
                var enemyParent = _enemiesGrid[i];
                var enemy = enemiesToUse[i];

                enemyParent.DestroyChildrenImmediate();
                enemy.transform.SetParent(enemyParent, true);
                enemy.transform.localPosition = Vector3.zero;

                enemy.SetStartingScale();
            }
        }

        /// <summary>Modify the outline status of the character received</summary>
        /// <param name="characterController">The character who outline will be modified</param>
        /// <param name="showOutline">Is is true active the outline</param>
        public void SetHeroOutline(UICharacterController characterController, bool showOutline) 
        {
            characterController.SetOutline(showOutline);
        }

        /// <summary>Modify the outline status of the enemy received</summary>
        /// <param name="enemyBase">The enemy who outline will be modified</param>
        /// <param name="showOutline">Is is true active the outline</param>
        public void SetEnemyOutline(EnemyBase enemyBase, bool showOutline) 
        {
            enemyBase.SetOutline(showOutline);
        }

        /// <summary>Modify the outline status of the character received</summary>
        /// <param name="characterController">The character who outline will be modified</param>
        /// <param name="damageFeedback">Is is true active the outline</param>
        public void SetPlayerDamageFeedback(UICharacterController characterController, string damageFeedback) 
        {
            characterController.ShowDamageFeedback(damageFeedback);

            _feedbackUIAnimator.gameObject.SetActive(true);
            _feedbackUIAnimator.Play();

            if (_waitForFeedbackEnds is null)
                _waitForFeedbackEnds = StartCoroutine(WaitForEndAnimation());

            IEnumerator WaitForEndAnimation() {
                yield return new WaitForSeconds(2);
                _feedbackUIAnimator.Stop();
                _feedbackUIAnimator.gameObject.SetActive(false);
                _waitForFeedbackEnds = null;
            }
        }
        
        /// <summary>Modify the outline status of the enemy received</summary>
        /// <param name="enemyBase">The enemy who outline will be modified</param>
        /// <param name="damageFeedback">Is is true active the outline</param>
        public void SetEnemyDamageFeedback(EnemyBase enemyBase, string damageFeedback) 
        {
            enemyBase.ShowDamageFeedback(damageFeedback);
        }

        /// <summary>Modify the enemy scale of the enemy received</summary>
        /// <param name="enemyBase">The enemy who scale will be modified</param>
        /// <param name="isIncreasing">Is is true increase the scale by a percetange, if not, set as default</param>
        public void ModifyEnemyScale(EnemyBase enemyBase, bool isIncreasing) 
        {
            enemyBase.ModifyScale(isIncreasing);
        }

        public async void ShowDiceFacing(bool playerWon, PairCompare pairCompare) {
            dieFacingParent.gameObject.SetActive(true);

            var playerDieInstance = Instantiate(dieFacingPrefab, diePlayerFacingParent.transform);
            var enemyDieInstance = Instantiate(dieFacingPrefab, dieEnemyFacingParent.transform);

            var playerDieRectTransform = (RectTransform)playerDieInstance.transform;
            var enemyDieRectTransform = (RectTransform)enemyDieInstance.transform;

            await Task.Yield();

            playerDieInstance.SetNumber(pairCompare.PlayerValue);
            enemyDieInstance.SetNumber(pairCompare.EnemyValue);

            playerDieRectTransform.pivot = new(0.5f, 0.5f);
            enemyDieRectTransform.pivot = new(0.5f, 0.5f);

            playerDieRectTransform.localPosition = Vector3.zero;
            enemyDieRectTransform.localPosition = Vector3.zero;

            playerDieRectTransform.anchorMin = Vector2.zero;
            enemyDieRectTransform.anchorMin = Vector2.zero;

            playerDieRectTransform.anchorMax = Vector2.one;
            enemyDieRectTransform.anchorMax = Vector2.one;

            playerDieRectTransform.offsetMin = playerDieRectTransform.offsetMax = Vector2.zero;
            enemyDieRectTransform.offsetMin = enemyDieRectTransform.offsetMax = Vector2.zero;

            await Task.Delay(1000);

            var playerMove = playerDieRectTransform.DOMove(dieFacingParent.position, 0.25f);
            var enemyMove = enemyDieRectTransform.DOMove(dieFacingParent.position, 0.25f);

            playerMove.onComplete += () => 
            {
                if (playerWon) 
                { 
                    playerDieRectTransform.DOShakeScale(1f);
                }
                else 
                { 
                    playerDieRectTransform.gameObject.SetActive(false);
                }
            };

            enemyMove.onComplete += () => 
            {
                if (!playerWon) 
                {
                    enemyDieRectTransform.DOShakeScale(1f);
                }
                else 
                {
                    enemyDieRectTransform.gameObject.SetActive(false);
                }
            };
        }

        public void HideDiceFacing() 
        {
            dieFacingParent.gameObject.SetActive(false);
            diePlayerFacingParent.transform.DestroyChildren();
            dieEnemyFacingParent.transform.DestroyChildren();
        }
    }
}
