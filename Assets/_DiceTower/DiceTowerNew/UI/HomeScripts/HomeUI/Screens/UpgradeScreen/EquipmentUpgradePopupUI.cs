using CBS.UI;
using DiceTower;
using Doozy.Runtime.UIManager.Components;
using Doozy.Runtime.UIManager.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        [SerializeField] private ParticleSystem _onUpgradeVFX;
        [SerializeField] private ParticleSystem _onUpgradeVFXEffect;
        [SerializeField] private ParticleSystem _onUpgradeVFXDices;

        [SerializeField] private DiceVisual[] diceVisuals;
        [SerializeField] List<Sprite> diceBackgrounds = new List<Sprite>();
        [SerializeField] private TextMeshProUGUI _levelPregressionAndEffectText;
        [SerializeField] private TextMeshProUGUI _currentLevelText;
        [SerializeField] private TextMeshProUGUI _upgradeDetailsText;
        [SerializeField] private TextMeshProUGUI _priceAmountText;
        [SerializeField] private TextMeshProUGUI _equipNameText;
        [SerializeField] private TextMeshProUGUI _equipTypeText;

        [SerializeField] private TextMeshProUGUI _maxLevelText;

        private Equipment _currentEquipment;
        public Action<EquipmentType, AbstractEnum> OnReqUpgrade;

        private ColorBlock _color;
        private ClientMsgSender _sender;
        private bool isUpgrade = false;

        private void Awake()
        {
            _onUpgrade.onClickEvent.AddListener(_OnUpgradeClick);
            _closeButton.onClickEvent.AddListener(_OnClose);
            _color = _onUpgrade.colors;
        }
        public async Task ShowAsync(Sprite icon, Equipment equipment, EquipmentUpgradeCost cost, int playerCoins, ClientMsgSender sender)
        {
            _sender = sender;
            gameObject.SetActive(true);
            _icon.sprite = icon;
            _currentEquipment = equipment;
            
            if (_currentEquipment.Level % 2 != 0 && isUpgrade)
            {
               await ActivateUpgradeVFX(_onUpgradeVFXDices);
            }
            else if(isUpgrade) 
            {
                await ActivateUpgradeVFX(_onUpgradeVFXEffect);
            }
            isUpgrade = false;

            var isMaxLevel = equipment.Level >= Consts.MaxEquipmentUpgradeLevel;
            _upgradeDetailsText.gameObject.SetActive(!isMaxLevel);

            if (!isMaxLevel)
            {
                _levelPregressionAndEffectText.text = $"Level {equipment.Level} of {Consts.MaxEquipmentUpgradeLevel}";
            }
            else
            {
                _levelPregressionAndEffectText.text = "Max Level";
            }

            _equipTypeText.text = equipment.EquipmentType.ToString();
            //_equipNameText.text = equipment.EquipmentType + ": " + equipment.EquipValue.Name;
            _equipNameText.text = equipment.EquipValue.Name;

            _levelPregressionAndEffectText.text += "\nEffect: " + equipment.Effect.ToString() + $" x{equipment.ElementMultiplier}" + "\n";

            for (int i = 0; i < diceVisuals.Length; i++)
            {
                diceVisuals[i].SetValue(equipment.Dices[i].DieValue.ToString());
                diceVisuals[i].SetBackground(diceBackgrounds[(int)equipment.Effect]);
                diceVisuals[i].SetTextColor(equipment.Effect);
            }
             _currentLevelText.text = equipment.Level.ToString();
           

            if (!isMaxLevel)
            {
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
            else
            {
                _priceAmountText.text = $"Upgrade \n (0)";
                _onUpgrade.interactable = false;
            }
        }

        public async void _OnUpgradeClick()
        {
            _onUpgrade.interactable = false;
            //VFX Icon animation
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Upgrade_UpgradeButton);
            ActivateUpgradeVFX(_onUpgradeVFX);
            isUpgrade = true;
           
            if (_currentEquipment.Level < Consts.MaxEquipmentUpgradeLevel)
            {
                OnReqUpgrade?.Invoke(_currentEquipment.EquipmentType, _currentEquipment.EquipValue);
            }

            _sender.ReqEquipmentUpgradeCost(_currentEquipment.EquipmentType, _currentEquipment.EquipValue, (msg) =>
            {
                Debug.Log("Show popup");
                ShowAsync(_icon.sprite, _currentEquipment, msg.Cost, msg.PlayerCoins, _sender);
            });
            //_OnClose();
        }

        public void _OnClose()
        {
            gameObject.SetActive(false);
        }

        public async Task ActivateUpgradeVFX(ParticleSystem particleSystem)
        {
            particleSystem.gameObject.SetActive(true);
            var animationDuration = Mathf.RoundToInt(particleSystem.main.duration);
            await Task.Delay(animationDuration * 1000);
            particleSystem.gameObject.SetActive(false);
        }
    } 
}
