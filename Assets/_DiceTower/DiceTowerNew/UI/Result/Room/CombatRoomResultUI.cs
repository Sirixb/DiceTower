using Doozy.Runtime.UIManager.Components;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public class CombatRoomResultUI : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text
            _titleText,
            _descriptionText,
            _continueButtonText,
            _coinPurseText,
            _totalCoinsBagText,
            _healthCountText;

        [SerializeField] private TMProWarpText _warpText;

        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Sprite _backgroundImage_win, _backgroundImage_lose, _background_middle;
        [SerializeField] private UIButton _onContinueButton;

        public Action OnContinue { get; set; }

        private void Start() 
        {
            _onContinueButton?.onClickEvent.AddListener(() => {
                _onContinueButton.interactable = false;
                OnContinue?.Invoke();
            });
        }

        public void SetHealthValue(int current, int max)
        {
            _healthCountText.text = $"{current}/{max}";
        }

        public void SetBetCoins(int value, bool isUsingBet = true)
        {
            //_coinPurseText.text = $"Current {(isUsingBet ? "bet" : "purse")} <sprite={Consts.IDs.CoinAssetBundleID}>{value}";
            _coinPurseText.text = $"{(value > 0 ? $"These are your Rewards!" : $"You lost your whole life")}";
        }

        public void SetCoinPurseTotal(int value)
        {
            _totalCoinsBagText.text = $"{(value > 0 ? $"+":value < 0 ? $"-":"")}{value}";
        }
        
        public void SetCoinResult(int value, bool wonRewards = false)
        {
            //_descriptionText.text = $"You have {(value > 0 ? $"won {value}" : value < 0 ? $"lost {Math.Abs(value)} " : "no granted ")} gold coins.";
            _descriptionText.text = $"{(value > 0 ? $"These are your Rewards!" : value < 0 ? $"You lost your whole life" : "no granted")}";

            if (wonRewards)
            {
                _descriptionText.text += $"\nYou have won equipment";
            }
        }

        public void SetWin(bool isPlayerWin)
        {
            _backgroundImage.sprite = isPlayerWin ? _backgroundImage_win : _backgroundImage_lose;

            _continueButtonText.text = isPlayerWin ? "Continue" : "Continue";
            _titleText.text = isPlayerWin ? "Congratulations" : "Defeat";
            _warpText.yCurveScaling = isPlayerWin ? 30 : 52;
            _warpText.WarpText();
        }
    }
}
