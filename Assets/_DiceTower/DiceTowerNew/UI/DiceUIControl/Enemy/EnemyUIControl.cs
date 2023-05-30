using Doozy.Runtime.Reactor.Animators;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        private List<DieUI> _dieInstances;
        private Coroutine _waitForFeedbackEnds;

        public bool IsPaired { get; set; }
        protected IEnemyBase Enemy { get; private set; }


        public virtual void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie) 
        {
            Enemy = enemy;
            _pool = pool;
            _dieInstances = new();
            _elementParent.DestroyChildren();
        }

        protected EnemyDieUI SpawnDie(Action<EnemyDieUI, int, DiePairInfo> OnSelectDie, int enemyIndex, DiePairInfo enemyDieIndex)
        {
            var die = _pool.Spawn<EnemyDieUI>(PoolType.EnemyDicePool, Consts.IDs.EnemyDieAssetBundleID, _elementParent.transform.position, _elementParent);
            die.SetValue(enemyDieIndex.Value?.ToString() ?? "?");
            die.SetOnDieClickEvent(() => 
            {
                OnSelectDie?.Invoke(die, enemyIndex, enemyDieIndex);
            });

            _dieInstances.Add(die);
            
            return die;
        }

        public void SetEventCamera(Camera camera)
        {
            _dieInstances.ForEach(x => x.SetEventCamera(camera));
        }

        public void SetActiveDice(int index, bool isActive)
        {
            _dieInstances[index]?.SetActiveDie(isActive);
        }

        public void EnabledDice(int index, bool enable)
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
