using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class EnemyUIControl : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private TextMeshProUGUI _thresholdText;
        [SerializeField] private UIButton _button;

        public Action OnPairingAction;

        private void Start() 
        {
            _button.onClickEvent.AddListener(OnPairing);
        }
        public void OnPairing()
        {
            OnPairingAction?.Invoke();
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
    }
}
