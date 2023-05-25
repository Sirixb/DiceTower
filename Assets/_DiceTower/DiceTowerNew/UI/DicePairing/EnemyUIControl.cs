using DG.Tweening;
using Doozy.Runtime.Reactor.Animators;
using Doozy.Runtime.UIManager.Animators;
using Doozy.Runtime.UIManager.Components;
using Spine.Unity;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace DiceTowerNew {
    public class EnemyUIControl : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private TextMeshProUGUI _thresholdText;
        [SerializeField] private UIButton _button;
        [SerializeField] private UISelectableColorAnimator _uISelectableColorAnimator;

        [SerializeField, Range(0, 1)] private float _increaseScalePercentageNormalized = 0.2f;
        [SerializeField] private SkeletonRendererCustomMaterials _skeletonRendererCustomMaterials;
        [SerializeField] private UIAnimator _uiAnimator;
        [SerializeField] private Transform _turnFeedback;
        [SerializeField] private TMP_Text _damageText;

        private Vector3 _enemyDefaultScale;
        private Coroutine _waitForFeedbackEnds;
        private EnemyBase _enemyBase;

        public Action OnPairingAction;

        public Vector3 DicePosition => _button?.transform.position ?? transform.position;
        public bool IsPaired { get; set; }
        public DieUI PlayerDieUI { get; set; }
        public static EnemyUIControl SelectedEnemyUIControl { get; set; }

        private void Start() 
        {
            _button.onClickEvent.AddListener(() => OnPairingAction?.Invoke());
        }

        public void Configure(EnemyBase enemyBase) 
        {
            _enemyBase = enemyBase;
            _enemyDefaultScale = _enemyBase.transform.localScale;
        }

        public void SetThresholdAmount(int value)
        {
            _thresholdText.text = value.ToString();
        }

        public void SetEventCamera(Camera camera)
        {
            _canvas.worldCamera = camera;
        }

        public void EnabledButton(bool enable)
        {
            _button.interactable = enable;
        }
        
        public void SetActiveDie(bool isShowing)
        {
            _button.gameObject.SetActive(isShowing);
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

            if (!string.IsNullOrEmpty(damageText)) {
                _damageText.text = damageText;
                _uiAnimator.Play();

                if (_waitForFeedbackEnds is null)
                    _waitForFeedbackEnds = StartCoroutine(WaitForEndAnimation());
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

        /// <summary>Register the enemy scale once was instantiated and set its parent and position</summary>
        public void SetStartingScale() 
        {
            _enemyDefaultScale = transform.localScale;
        }

        /// <summary>Modify the enemy transform scale using DoTween. Its default scale is multiplied by increase percentage</summary>
        /// <param name="isIncreasing">If is increasing or setting as default</param>
        public void ModifyScale(bool isIncreasing) 
        {
            _enemyBase.transform.DOScale(isIncreasing ? _enemyDefaultScale * (1 + _increaseScalePercentageNormalized) : _enemyDefaultScale, 0.1f);
        }
    }
}
