using DG.Tweening;
using Doozy.Runtime.Reactor.Targets;
using Doozy.Runtime.UIManager.Animators;
using Doozy.Runtime.UIManager.Components;
using System;
using TMPro;
using UnityEngine;

namespace DiceTowerNew {
    public class EnemyUIControl : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private TextMeshProUGUI _thresholdText;
        [SerializeField] private UIButton _button;
        [SerializeField] private UISelectableColorAnimator _uISelectableColorAnimator;

        public Action OnPairingAction;

        public bool IsPaired { get; set; }
        public DieUI PlayerDieUI { get; set; }
        public static EnemyUIControl SelectedEnemyUIControl { get; set; }

        private void Start() 
        {
            _button.onClickEvent.AddListener(() => OnPairingAction?.Invoke());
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
    }
}
