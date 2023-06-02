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
    public class UpgradeItemUI : EquipmentUI
    {
        public Action OnClick { get; set; }
        [SerializeField] private UIButton _button;

        public override void SetInfo(Sprite icon, string level)
        {
            base.SetInfo(icon, level);

            _button.onClickEvent.RemoveAllListeners();
            _button.onClickEvent.AddListener(_OnClick);
        }

        public void _OnClick()
        {
            OnClick?.Invoke();
        }
    }
}
