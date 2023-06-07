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
        [SerializeField] private Image _containerImage;
        [SerializeField] private Sprite _redContainer;
        [SerializeField] private Sprite _yellowContainer;
        [SerializeField] private GameObject _upgradeIconObject;

        public Action OnClick { get; set; }
        [SerializeField] private UIButton _button;

      
        public void SetInfo(Sprite icon, int level, bool enabled)
        {
            _icon.sprite = icon;
            _levelText.text = level.ToString();

            _button.enabled = enabled;

            _button.onClickEvent.RemoveAllListeners();
            _levelText.transform.parent.gameObject.SetActive(enabled);
            SetUpgradeIconEnable(enabled);

            if (enabled)
            {
                _icon.color = Color.white;
                _containerImage.sprite = _redContainer;
                _button.onClickEvent.AddListener(_OnClick);
            }
            else
            {
                _icon.color = Color.black;
                _containerImage.sprite = _yellowContainer;
            }
        }

        public void SetUpgradeIconEnable(bool enabled)
        {
            _upgradeIconObject.SetActive(enabled);

        }


        public void _OnClick()
        {
            OnClick?.Invoke();
        }
    }
}
