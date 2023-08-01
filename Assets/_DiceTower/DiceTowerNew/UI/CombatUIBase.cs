using DG.Tweening;
using Doozy.Runtime.Reactor.Animators;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public abstract class CombatUIBase : RoomUIBase
    {
        [Header("Base Fields")]
        [SerializeField] protected Image _background;
        [SerializeField] protected PlayerStatsUI _statsUI;
        [SerializeField] protected PlayerDiceUIControl _diceUI;

        [Space(15)]
        [SerializeField] protected BetUIControl _betController;
        [SerializeField] protected BetIncreasedUIControl _betIncreasedUIControl;
        [SerializeField] protected UIButton _doubleBetButton;

        [Space(15)]
        [SerializeField] protected CombatActivityResultUIControl _combatResult;
        [SerializeField] protected UIAnimator _feedbackUIAnimator, _extraDamageFeedbackAnimator;
        [SerializeField] protected TMP_Text _extraDamageFeedbackText;
        [SerializeField] protected CanvasGroup playerDiceCanvasGroup;

        //[SerializeField] protected PlayerDieUI dieFacingPrefab;
        [Space(15)]
        [SerializeField] protected RectTransform diceStoreLayout;
        [SerializeField] protected RectTransform dieFacingParent;
        [SerializeField] protected RectTransform diePlayerFacingParent, dieEnemyFacingParent;

        /// <summary>Main 3D dice controller. Used only for spawn 3d dice</summary>
        [Space(15)]
        [SerializeField] private EnemyDiceController3D _enemyDiceController3D;
        [field: SerializeField] public Transform HeroContainer { get; protected set; }
        [field: SerializeField] public bool IsShowingDoublePopUps { get; protected set; }
        
        private Coroutine _waitForFeedbackEnds;

        protected CanvasGroup CanvasGroup { get; private set; }
        protected PoolManager PoolManager { get; private set; }
        public PlayerStatsUI StatsUI => _statsUI;
        public PlayerDiceUIControl DiceUI => _diceUI;
        public BetUIControl BetUIControl => _betController;
        public override IActivityResultUIControlBase ResultControl => _combatResult;
		public CombatActivityResultUIControl CombatActivityResultUIControl => _combatResult;

		public override void OnInitialize() 
        {
            _feedbackUIAnimator.gameObject.SetActive(false);
            dieFacingParent.gameObject.SetActive(false);
            _extraDamageFeedbackText.gameObject.SetActive(false);
            _background.gameObject.SetActive(true);

            // Modify the background depth to be in back of every 3D element (simulating order in layer with 3D elements)
            var position = _background.transform.position;
            position.z = Consts.BackgroundDepth;
            _background.transform.position = position;

            // If the BetUIControl is showing popUps, configure the bet UI
            BetUIControl.UIContainer.gameObject.SetActive(IsShowingDoublePopUps);
            SetActiveBetSlider(false);
        }

        ClientMsgSender _netSender;
        GameAssetsManager gameAssetsManager;
        public void Initialize(ClientMsgSender _netSender, GameAssetsManager gameAssetsManager)
        {
            this._netSender = _netSender;
            this.gameAssetsManager = gameAssetsManager;
        }

        [SerializeField] GameObject fieldDataPrefab;
        [SerializeField] Transform parent;
        [SerializeField] List<RunEquipmentUI> RunEquipments = new List<RunEquipmentUI>();
        [SerializeField] GameObject runEquipmentPanel;

        public void ShowEquipment()
        {
            _netSender.ReqCurrentEquipmentRunData((msg) =>
            {
                if (RunEquipments.Count <= 0)
                {
                    for (int i = 0; i < msg.equipment.Count; i++)
                    {
                        GameObject panelObject = Instantiate(fieldDataPrefab, parent);
                        RunEquipmentUI _runEquipmentUI = panelObject.GetComponent<RunEquipmentUI>();
                        RunEquipments.Add(_runEquipmentUI);
                    }
                }
                for (int i = 0; i < RunEquipments.Count; i++)
                {
                    RunEquipments[i].ShowCurrentEquipment(msg.equipment[i], gameAssetsManager);
                }
                runEquipmentPanel.gameObject.SetActive(true);
            });
        }

        public void RegisterPoolManager(PoolManager poolManager) 
        {
            PoolManager = poolManager;
        }

        public void SetCanvasInteractable(bool isInteractable)
        {
            if (playerDiceCanvasGroup != null && playerDiceCanvasGroup.interactable != isInteractable)
            {
                playerDiceCanvasGroup.interactable = isInteractable;
            }
        }

        public void SetActiveBetSlider(bool isActive)
        {
            _doubleBetButton.gameObject.SetActive(isActive);
        }

        public void SubscribeBetAction(Action<bool> onBetDefined)
        {
            onBetDefined += onDoubleBet =>
            { 
                // If the bet is double, show the popUp that indicates that the bet is doubled
                if (onDoubleBet)
                { 
                    _betIncreasedUIControl.ShowTimeredPopUp();

                    if (!IsShowingDoublePopUps)
                    { 
                        _doubleBetButton.onClickEvent.RemoveAllListeners();
                        SetActiveBetSlider(false);
                    }
                }
            };

            if (IsShowingDoublePopUps)
            {
				BetUIControl.UnBindOnAcceptAction(onBetDefined);
                BetUIControl.BindOnAcceptAction(onBetDefined);
            }
            else
            {
                // Commented to be used more than once
                //_doubleBetSlider.onClickEvent.RemoveAllListeners();
                _doubleBetButton.onClickEvent.AddListener(() => onBetDefined?.Invoke(true));
            }
        }

        public UICharacterController InstantiateHero(PlayerRunData playerRunData) 
        {
            HeroContainer.DestroyChildrenImmediate();
            var _heroController = PoolManager.Spawn<UICharacterController>(
                PoolType.HeroFrontPool, 
                Consts.IDs.GetHeroUIAssetBundleID(playerRunData.HeroType), 
                HeroContainer.transform.position, 
                HeroContainer.transform);

            _heroController.StateMachineController.SetAndPlayAnimation(StateMachineAnimationType.Idle);
            _heroController.transform.localScale = Vector3.one;
            
            var heroRectTransform = _heroController.GetComponent<RectTransform>();
            heroRectTransform.anchorMin = Vector2.zero;
            heroRectTransform.anchorMax = Vector2.one;
            heroRectTransform.offsetMin = heroRectTransform.offsetMax = Vector2.zero;

            return _heroController;
        }

        public async Task<Dictionary<IEnemyBase, Dice3D[]>> RollEnemyDice3D(Dictionary<IEnemyBase, EnemyEquipment[]> equipments3D)
        {
            return await _enemyDiceController3D.RollDice(equipments3D);
        }

        public async Task StoreDiceInLayout(int dieIndex)
        {
            await DiceUI.DiceController3D.SetDiceParent(diceStoreLayout, dieIndex, true);
        }

        /// <summary>
        /// Funciton used to reveal the dice of the enemies
        /// </summary>
        /// <param name="enemies"></param>
        /// <param name="diceEnemyDatas"></param>
        public virtual void RevealEnemiesDice(IEnemyBase[] enemies, IDiceEnemyData[] diceEnemyDatas)
        {
            if (enemies is not null and { Length: > 0 } && diceEnemyDatas is not null and { Length: > 0 })
            {
                foreach (var enemy in enemies)
                {
                    if (enemy.EnemyData is not IDiceEnemyData)
                    {
                        continue;
                    }
                    
                    var dieEnemyData = diceEnemyDatas.FirstOrDefault(x => x.EnemyIndex == enemy.EnemyData.EnemyIndex);
                    if (dieEnemyData is not null)
                    { 
                        enemy.EnemyUIControl.RevealEnemyDice(dieEnemyData);
                    }
                }
            }
            else
            {
                Debug.LogWarning($"<color=red>The enemy which we tried to reveal theirs dice is null or their data is empty</color>");
            }
        }

        public abstract void HideEnemiesDice(IEnemyBase[] enemies, IDiceEnemyData[] diceEnemyDatas);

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
        public void SetEnemyOutline(IEnemyBase enemyBase, bool showOutline) 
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
        public virtual void SetEnemyDamageFeedback(IEnemyBase enemyBase, string damageFeedback) 
        {
            enemyBase.ShowDamageFeedback(damageFeedback);
        }

        //public async void ShowDiceFacing(bool playerWon, PairCompare pairCompare) {
        //    dieFacingParent.gameObject.SetActive(true);

        //    var playerDieInstance = Instantiate(dieFacingPrefab, diePlayerFacingParent.transform);
        //    var enemyDieInstance = Instantiate(dieFacingPrefab, dieEnemyFacingParent.transform);

        //    var playerDieRectTransform = (RectTransform)playerDieInstance.transform;
        //    var enemyDieRectTransform = (RectTransform)enemyDieInstance.transform;

        //    await Task.Yield();

        //    playerDieInstance.SetValue(pairCompare.PlayerDieValue.ToString());
        //    enemyDieInstance.SetValue(pairCompare.EnemyDiceAndThresholdValue.ToString());

        //    playerDieRectTransform.pivot = new(0.5f, 0.5f);
        //    enemyDieRectTransform.pivot = new(0.5f, 0.5f);

        //    playerDieRectTransform.localPosition = Vector3.zero;
        //    enemyDieRectTransform.localPosition = Vector3.zero;

        //    playerDieRectTransform.anchorMin = Vector2.zero;
        //    enemyDieRectTransform.anchorMin = Vector2.zero;

        //    playerDieRectTransform.anchorMax = Vector2.one;
        //    enemyDieRectTransform.anchorMax = Vector2.one;

        //    playerDieRectTransform.offsetMin = playerDieRectTransform.offsetMax = Vector2.zero;
        //    enemyDieRectTransform.offsetMin = enemyDieRectTransform.offsetMax = Vector2.zero;

        //    await Task.Delay(1000);

        //    var playerMove = playerDieRectTransform.DOMove(dieFacingParent.position, 0.25f);
        //    var enemyMove = enemyDieRectTransform.DOMove(dieFacingParent.position, 0.25f);

        //    playerMove.onComplete += () => 
        //    {
        //        if (playerWon) 
        //        { 
        //            playerDieRectTransform.DOShakeScale(1f);
        //        }
        //        else 
        //        { 
        //            playerDieRectTransform.gameObject.SetActive(false);
        //        }
        //    };

        //    enemyMove.onComplete += () => 
        //    {
        //        if (!playerWon) 
        //        {
        //            enemyDieRectTransform.DOShakeScale(1f);
        //        }
        //        else 
        //        {
        //            enemyDieRectTransform.gameObject.SetActive(false);
        //        }
        //    };
        //}
        
        public async Task ShowDice3DFacing(bool playerWon, PairCompare pairCompare, int? weaknessAdventage = null) 
        {
            dieFacingParent.gameObject.SetActive(true);

            // Get players references
            var playerDieReference = DiceUI.DiceController3D.dices.FirstOrDefault(x => x.DieIndex == pairCompare.PlayerDieIndex);
            var enemyDieReference =  _enemyDiceController3D.GetDie3D(pairCompare.EnemyIndex, pairCompare.EnemyDiceAndThresholdIndex);

            var enemyReferenceTransform = enemyDieReference.transform.parent.parent.parent;//Goblin, Arc, Orc
            if(enemyReferenceTransform.transform.name == "Damage_Canvas") 
            {
                 enemyReferenceTransform = enemyReferenceTransform.transform.parent;//Warlock
            }

            AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Combat_DiceAssign);
            // Set the dice into their corresponding parents
            _enemyDiceController3D.SetDiceParent(dieEnemyFacingParent, pairCompare.EnemyIndex, pairCompare.EnemyDiceAndThresholdIndex, true, 0.5f);
            await DiceUI.DiceController3D.SetDiceParent(diePlayerFacingParent, pairCompare.PlayerDieIndex, true, 0.5f);


            // Wait until the dice are in their corresponding parents
            while (playerDieReference.transform.localPosition.x != 0
                && enemyDieReference.transform.localPosition.x != 0)
            {
                await Task.Yield();
            }

            // Show player extra damage if it has
            if (weaknessAdventage is not null and > 0)
            {
                var damageEffect = weaknessAdventage.Value;
                playerDieReference.transform.DOShakeScale(0.25f);
                playerDieReference.UpdateDesireFace((pairCompare.PlayerDieValue + damageEffect).ToString());
                ShowExtraDamageFeedback(damageEffect.ToString());
            }

            // Wait a time to show the dice facing
            await Task.Delay(500);

            //// Change the parent of the dice to the dieFacing moving to the center of the screen
            //_enemyDiceController3D.SetDiceParent(dieFacingParent, pairCompare.EnemyIndex, pairCompare.EnemyDiceAndThresholdIndex, true, 1f, Ease.InElastic);
            //await DiceUI.DiceController3D.SetDiceParent(dieFacingParent, pairCompare.PlayerDieIndex, true, 1f, Ease.InElastic);

            //while (playerDieReference.transform.position.x != dieFacingParent.position.x
            //    && enemyDieReference.transform.position.x != dieFacingParent.position.x)
            //{
            //    await Task.Yield();
            //}

            
            var YScale = (playerWon ? playerDieReference : enemyDieReference).transform.localScale.y;
            (playerWon ? playerDieReference : enemyDieReference).transform.DOScale(YScale * 1.25f, 0.4f).SetEase(Ease.OutElastic);
            (playerWon ? enemyDieReference  : playerDieReference).transform.DOScale(YScale * 0.75f, 0.4f);
            (playerWon ? playerDieReference : enemyDieReference).SetGlow(true);
            (playerWon ? playerDieReference : enemyDieReference).SetDiceVFX();
            if (playerWon) {playerDieReference.SetEnemyVFX(enemyReferenceTransform);}
            //(playerWon ? playerDieReference : enemyDieReference).SetVFX();

            await Task.Delay(500);
            playerDieReference.transform.DOMoveX(playerDieReference.transform.position.x - 100, 0.5f);
            enemyDieReference.transform.DOMoveX(enemyDieReference.transform.position.x + 100, 0.5f);

            await Task.Delay(750);
            (playerWon ? enemyDieReference : playerDieReference).SetActiveDie(false);
            (!playerWon ? enemyDieReference : playerDieReference).SetActiveDie(false);
        }

        public void ShowExtraDamageFeedback(string damageText)
        {
            _extraDamageFeedbackText.gameObject.SetActive(true);

            if (!string.IsNullOrEmpty(damageText))
            {
                _extraDamageFeedbackText.text = $"Extra Damage +{damageText}";
                _extraDamageFeedbackAnimator.Play();

                if (_waitForFeedbackEnds is null)
                {
                    _waitForFeedbackEnds = StartCoroutine(WaitForEndAnimation());
                }
            }

            #region ShowDamageFeedback - Internal
            IEnumerator WaitForEndAnimation()
            {
                yield return new WaitForSeconds(0.75f);
                _extraDamageFeedbackAnimator.Stop();
                _extraDamageFeedbackText.gameObject.SetActive(false);
                _waitForFeedbackEnds = null;
            }
            #endregion ShowDamageFeedback - Internal
        }

        public void HideDiceFacing() 
        {
            dieFacingParent.gameObject.SetActive(false);
            diePlayerFacingParent.transform.DestroyChildren();
            dieEnemyFacingParent.transform.DestroyChildren();
        }

        public void ClearDiceInLayout()
        { 
            diceStoreLayout.DestroyChildren();
        }
        
        public void ClearEnemyDice()
        { 
            _enemyDiceController3D.ClearDices();
        }
    }
}
