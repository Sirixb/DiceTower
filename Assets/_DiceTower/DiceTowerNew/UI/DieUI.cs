using Doozy.Runtime.UIManager.Components;
using System;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class DieUI : PoolManagedBehavior
    {
        [SerializeField] protected Canvas _canvas;
        [SerializeField] protected CanvasGroup _canvasGroup;
        [SerializeField] protected UIButton _dieButton;
        [SerializeField] protected TMP_Text _dieValueText;

        public Action OnDieCliked;

        public bool IsPaired { get; private set; }
        public Vector3 DicePosition => _dieButton?.transform.position ?? transform.position;

        private void Start()
        {
            _dieButton.onClickEvent.AddListener(() => OnDieCliked?.Invoke());
        }

        public void SetPairedStatus(bool isPaired)
        {
            IsPaired = isPaired;
        }
        
        /// <summary>
        /// Activate or deactivate the die object
        /// </summary>
        /// <param name="isShowing"></param>
        public void SetActiveDie(bool isShowing)
        {
            _canvasGroup.interactable = isShowing;
            _canvasGroup.alpha = isShowing ? 1 : 0;
            //_dieButton.gameObject.SetActive(isShowing);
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
