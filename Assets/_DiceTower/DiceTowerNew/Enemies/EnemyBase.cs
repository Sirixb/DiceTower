using DG.Tweening;
using Doozy.Runtime.Reactor.Animators;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace DiceTowerNew
{
    //public abstract class EnemyBase<T> : EnemyBase where T : EnemyBaseData
    //{

    //    protected abstract void OnInit(T data, Action<EnemyBase> OnPairing);
    //}

    public interface IEnemyBase
    {
        public void Init(EnemyBaseData data, Action<EnemyBase> OnPairing, Camera camera);

    }

    public abstract class EnemyBase : PoolManagedBehavior, IEnemyBase
    {
        [SerializeField, Range(0, 1)] private float _increaseScalePercentageNormalized = 0.2f;
        [SerializeField] private SkeletonRendererCustomMaterials _skeletonRendererCustomMaterials;
        [SerializeField] private UIAnimator _uiAnimator;
        [SerializeField] private Transform _turnFeedback;
        [SerializeField] private TMP_Text _damageText;

        private Vector3 _enemyDefaultScale;
        private EnemyBaseData _data;
        private Coroutine _waitForFeedbackEnds;
        public EnemyBaseData Data => _data;

        public EnemyRaceType Type { get; protected set; }
        [field: SerializeField] public EnemyUIControl EnemyUIControl { get; protected set; }
        [field: SerializeField] public WorldStateMachineController StateMachineController { get; private set; }

        public virtual void OnGameStarted() { }
        public abstract void OnBetIncreased();

        void IEnemyBase.Init(EnemyBaseData data, Action<EnemyBase> OnPairing, Camera camera)
        {
            _data = (EnemyBaseData)data.Clone();
            EnemyUIControl.SetEventCamera(camera);
            _enemyDefaultScale = transform.localScale;
            Init(_data, OnPairing);
        }

        public abstract void InteractionEnabled(bool enabled);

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
                    _waitForFeedbackEnds = StartCoroutine(WaitForEndAnimation());
            }

            IEnumerator WaitForEndAnimation() {
                yield return new WaitForSeconds(2);
                _uiAnimator.Stop();
                _damageText.gameObject.SetActive(false);
                _waitForFeedbackEnds = null;
            }
        }
        
        /// <summary>Register the enemy scale once was instantiated and set its parent and position</summary>
        public void SetStartingScale() 
        {
            _enemyDefaultScale = transform.localScale;
        }

        /// <summary>Modify the enemy transform scale using DoTween. Its default scale is multiplied by increase percentage</summary>
        /// <param name="isIncreasing">If is increasing or setting as default</param>
        public void ModifyScale(bool isIncreasing) 
        {
            transform.DOScale(isIncreasing ? _enemyDefaultScale * (1 + _increaseScalePercentageNormalized) : _enemyDefaultScale, 0.1f);
        }

        protected virtual void Init(EnemyBaseData data, Action<EnemyBase> OnPairing) { }
    }
}