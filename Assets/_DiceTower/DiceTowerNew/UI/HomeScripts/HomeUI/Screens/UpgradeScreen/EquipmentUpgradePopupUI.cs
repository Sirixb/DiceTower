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
    public class EquipmentUpgradePopupUI : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private UIButton _closeButton;
        [SerializeField] private UIButton _onUpgrade;

        [SerializeField] private TextMeshProUGUI[] _dicesText;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private TextMeshProUGUI _priceAmountText;
        [SerializeField] private TextMeshProUGUI _equipNameText;
        [SerializeField] private TextMeshProUGUI _maxLevelText;
        [SerializeField] private TextMeshProUGUI _effectNameText;

        private Equipment _currentEquipment;
        public Action<EquipmentType, AbstractEnum> OnReqUpgrade;

        private ColorBlock _color;

        private void Awake()
        {
            gameObject.SetActive(false);
            _onUpgrade.onClickEvent.AddListener(_OnUpgradeClick);
            _closeButton.onClickEvent.AddListener(_OnClose);

            _color = _onUpgrade.colors;
        }

        public void Show(Sprite icon, Equipment equipment, EquipmentUpgradeCost cost, int playerCoins)
        {
            gameObject.SetActive(true);
            _icon.sprite = icon;

            _levelText.text = equipment.Level.ToString();
            _equipNameText.text = equipment.EquipmentType + ": " + equipment.EquipValue.Name;
            _effectNameText.text = "Effect: " + equipment.Effect.ToString() + "\n";

            for (int i = 0; i < _dicesText.Length; i++)
            {
                _dicesText[i].text = equipment.Dices[i].DieValue.ToString();
            }

            _currentEquipment = equipment;

            var costAmount = cost.Currencies[0].Item2;

            var canBuy = playerCoins >= costAmount;
            var enoughtToBattle_test = playerCoins - costAmount >= 4; // this is to prevent the coins reaching below zero when in battle.

            _onUpgrade.interactable = canBuy && enoughtToBattle_test;

            if (canBuy && enoughtToBattle_test)
            {
                _priceAmountText.text = $"Upgrade \n ({cost.Currencies[0].Item2})";
            }
            else
            {
                _priceAmountText.text = $"Need {costAmount - (playerCoins - 4)} coins more!";
            }
        }

        public void _OnUpgradeClick()
        {
            OnReqUpgrade?.Invoke(_currentEquipment.EquipmentType, _currentEquipment.EquipValue);
            _OnClose();
        }

        public void _OnClose()
        {
            gameObject.SetActive(false);
        }
    }
}
