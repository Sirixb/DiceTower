using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class DieUI : PoolManagedBehavior
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private UIButton _button;

        public Action OnDieCliked;

        private void Start() 
        {
            _button.onClickEvent.AddListener(_OnDieClicked);
        }

        public void SetNumber(int value)
        {
            _text.text = value.ToString();
        }

        public void EnabledButton(bool enabled)
        {
            _button.interactable = enabled;
        }

        // Called from the editor
        public void _OnDieClicked()
        {
            OnDieCliked?.Invoke();
        }
    }
}
