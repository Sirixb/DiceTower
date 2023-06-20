using Doozy.Runtime.Reactor.Targets;
using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Animators;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public abstract class DieUI : PoolManagedBehavior
    {
        [SerializeField] protected Canvas _canvas;
        [SerializeField] protected CanvasGroup _canvasGroup;
        [SerializeField] protected UIButton _dieButton;
        [SerializeField] protected TMP_Text _dieValueText;
        [SerializeField] protected Image _dieBackground;

        [SerializeField] private UISelectableColorAnimator _colorAnimator;

        public Action OnDieCliked;
        protected RectTransform _rectTransform;

        public bool IsPaired { get; private set; }
        public Vector3 DieStartPosition { get; private set; }
        public Vector3 DicePosition => _dieButton?.transform.position ?? transform.position;
        public Vector3 DieSizeDelta => RectTransform.sizeDelta;
        protected RectTransform RectTransform { get => _rectTransform ?? (_rectTransform = transform as RectTransform); }

        public void SetDieColor(Color32 color)
        {
           // _colorTarget.color = color;

            _colorAnimator.normalAnimation.startColor = color;
            _colorAnimator.highlightedAnimation.startColor = color;
            _colorAnimator.pressedAnimation.startColor = color;
            _colorAnimator.selectedAnimation.startColor = color;
            _colorAnimator.disabledAnimation.startColor = color;

            _dieBackground.color = color;
        }


        public void SetDieTextColor(Color32 color)
        {
            _dieValueText.color = color;
        }

        private void Start()
        {
            _dieButton.onClickEvent.AddListener(() => OnDieCliked?.Invoke());
        }

        public void SetPairedStatus(bool isPaired)
        {
            IsPaired = isPaired;
        }

        /// <summary>Register the starting position of the die to return to this one when it's necessary</summary>
        public void SetStartingPosition()
        {
            DieStartPosition = RectTransform.position;
        }

        /// <summary>
        /// Activate or deactivate the die object
        /// </summary>
        /// <param name="isShowing"></param>
        public async void SetActiveDie(bool isShowing)
        {
            if (isShowing && !_dieButton.gameObject.activeInHierarchy)
            { 
                _dieButton.gameObject.SetActive(true);
                await Task.Yield();
            }

            _canvas.enabled = isShowing;
        }
        
        public void SetValue(string value)
        {
            _dieValueText.text = value;
        }

        public void EnabledButton(bool enabled)
        {
            _dieButton.interactable = enabled;
        }

        public void SetEventCamera(Camera camera)
        {
            _canvas.worldCamera = camera;
        }

        public void SetOnDieClickEvent(Action onClickDie)
        {
            OnDieCliked = onClickDie;
        }
    }
}
