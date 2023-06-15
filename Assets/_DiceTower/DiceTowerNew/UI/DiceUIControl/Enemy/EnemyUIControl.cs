using DiceTower;
using DiceTower.Minigames.TilesAndTraps;
using Doozy.Runtime.Reactor.Animators;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

namespace DiceTowerNew
{
    public abstract class EnemyUIControl : MonoBehaviour
    {
        [SerializeField] protected Transform _elementParent;
        [SerializeField] protected SkeletonRendererCustomMaterials _skeletonRendererCustomMaterials;
        [SerializeField] protected UIAnimator _uiAnimator;
        [SerializeField] protected Transform _turnFeedback;
        [SerializeField] protected TMP_Text _damageText;

        protected PoolManager _pool;
        private List<EnemyDieUI> _dieInstances;
        private Coroutine _waitForFeedbackEnds;

        public bool IsPaired { get; set; }
        protected IEnemyBase Enemy { get; private set; }

        public int DieCount => _dieInstances?.Count ?? 0;
        public DieUI GetDieUI(int index) => _dieInstances?.ElementAtOrDefault(index);

        public virtual void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie) 
        {
            Enemy = enemy;
            _pool = pool;
            _dieInstances = new();
            _damageText.gameObject.SetActive(false);
            _elementParent.gameObject.SetActive(true);
            _elementParent.DestroyChildren();
        }

        protected EnemyDieUI SpawnDieAndThreshold(Action<EnemyDieUI, int, DiePairInfo> OnSelectDie, int enemyIndex, DiePairInfo enemyDieIndex)
        {
            var die = _pool.Spawn<EnemyDieUI>(PoolType.EnemyDicePool, Consts.IDs.EnemyDieAssetBundleID, _elementParent.transform.position, _elementParent);

            die.SetDieIndex(enemyDieIndex.Index);
            die.SetDieColor(Utils.GetDieEffectColor(Enemy.EnemyData.Weakness));
            die.SetValue(enemyDieIndex.Value?.ToString() ?? "?");
            die.SetStartingPosition();
            die.SetOnDieClickEvent(() => 
            {
                OnSelectDie?.Invoke(die, enemyIndex, enemyDieIndex);
            });

            _dieInstances.Add(die);

            return die;
        }

        public abstract void OnBetIncreased();

        public void RevealEnemyDice(IDiceEnemyData diceEnemyData)
        {
            // Iterate for each selected equipment a define its UI pair
            for (int dieIndex = 0; dieIndex < diceEnemyData.EquipmentsToUse.Count; dieIndex++)
            {
                var equipment = diceEnemyData.EquipmentsToUse[dieIndex];
                var dieUI = _dieInstances?.FirstOrDefault(x => x.AttachedDieIndex == equipment.DiceAndThresholdIndex);

                dieUI?.SetValue(equipment.CurrentValue.ToString());
            }
        }
        
        public void HideEnemyDice(IDiceEnemyData diceEnemyData)
        {
            if (diceEnemyData.EquipmentsToUse is not null)
            { 
                for (int dieIndex = 0; dieIndex < diceEnemyData.EquipmentsToUse.Count; dieIndex++)
                {
                    _dieInstances.ElementAtOrDefault(dieIndex).SetValue("?");
                }
            }
        }

        public void SetEventCamera(Camera camera)
        {
            _dieInstances.ForEach(x => x.SetEventCamera(camera));
        }

        public void SetActiveDiceAndThreshold(bool isActive)
        {
            _dieInstances.ForEach(x => x?.SetActiveDie(isActive));
        }
        
        public void SetActiveDiceAndThreshold(int index, bool isActive)
        {
            _dieInstances.ElementAtOrDefault(index)?.SetActiveDie(isActive);
        }

        /// <summary>Set enable or not all Dice or Threshold instances</summary>
        /// <param name="enable">Determine if the Dice or Threshold is enabled or not</param>
        public void EnabledDiceAndThreshold(bool enable)
        {
            _dieInstances?.ForEach(x => x?.EnabledButton(enable));
        }

        /// <summary>Set enable or not a specific Dice or Threshold instance</summary>
        /// <param name="index">The Dice or Threshold instance index</param>
        /// <param name="enable">Determine if the Dice or Threshold is enabled or not</param>
        public void EnabledDiceAndThreshold(int index, bool enable)
        {
            _dieInstances[index]?.EnabledButton(enable);
        }

        /// <summary>Define if the enemy will active the custom material component that active the outline</summary>
        /// <param name="isSetOutline">Is is true active the outline</param>
        public void SetOutline(bool isSetOutline) 
        {
            // Comented until the enemy asssets could show outline
            //_skeletonRendererCustomMaterials.enabled = damageText;
            _turnFeedback.gameObject.SetActive(isSetOutline);
        }

        /// <summary>Define the damage that the enemy received. The animation will be Ping-Pong to reset its values</summary>
        /// <param name="damageText">Text of the damage</param>
        public void ShowDamageFeedback(string damageText) 
        {
            _damageText.gameObject.SetActive(true);

            if (!string.IsNullOrEmpty(damageText)) 
            {
                _damageText.text = damageText;
                _uiAnimator.Play();

                if (_waitForFeedbackEnds is null) 
                {
                    _waitForFeedbackEnds = StartCoroutine(WaitForEndAnimation());
                }
            }

            #region ShowDamageFeedback - Internal
            IEnumerator WaitForEndAnimation() 
            {
                yield return new WaitForSeconds(2);
                _uiAnimator.Stop();
                _damageText.gameObject.SetActive(false);
                _waitForFeedbackEnds = null;
            }
            #endregion ShowDamageFeedback - Internal
        }
    }
}
