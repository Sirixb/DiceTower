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
    public class UpgradeItemUI : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _levelText;

        public Action OnClick { get; set; }
        [SerializeField] private UIButton _button;

        public void SetInfo(Sprite icon, string level)
        {
            _icon.sprite = icon;
            _levelText.text = level;

            _button.onClickEvent.RemoveAllListeners();
            _button.onClickEvent.AddListener(_OnClick);
        }

        public void _OnClick()
        {
            OnClick?.Invoke();
        }
    }
}
