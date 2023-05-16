using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class CombatRoomResultUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _totalCoinsBagText;
        [SerializeField] private TextMeshProUGUI _healthCountText;
        [SerializeField] private TextMeshProUGUI _totalCoinsText;
        [SerializeField] private TextMeshProUGUI _lostCoinsText;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _continueButtonText;

        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Button _onContinueButton;

        [SerializeField] private Color _winColor = Color.blue;
        [SerializeField] private Color _loseColor = Color.red;

        public Action OnContinue { get; set; }

        public void SetHealthValue(int current, int max)
        {
            _healthCountText.text = $"{current}/{max}";
        }

        public void SetCoinPurseTotal(int value)
        {
            var txt = value.ToString();
            _totalCoinsText.text = txt;
            _totalCoinsBagText.text = txt;
        }
        
        public void SetLostCoins(int value)
        {
            _lostCoinsText.text = $"You have lost {value} gold coins.";
        }

        public void SetWin(bool isPlayerWin)
        {
            _continueButtonText.text = isPlayerWin ? "Continue" : "Run Summary";
            _titleText.text = isPlayerWin ? "Congratulations" : "Defeat";

            _backgroundImage.color = isPlayerWin ? _winColor : _loseColor;
        }

        public void _OnContinue()
        {
            OnContinue?.Invoke();
        }
    }
}
