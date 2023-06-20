using DiceTower;
using Doozy.Runtime.UIManager.Components;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public class NPCRoomResultUI : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text
            _titleText,
            _descriptionText,
            _continueButtonText,
            _coinPurseText,
            _totalCoinsBagText,
            _healthCountText;

        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Sprite _backgroundImage_win, _backgroundImage_lose, _backgroundImage_loseMinigame, _backgroundImage_tie;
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
            _coinPurseText.text = $"Current {(isUsingBet ? "bet" : "purse")} <sprite={Consts.IDs.CoinAssetBundleID}>{value}";
        }
        
        public void SetCoinPurseTotal(int value)
        {
            _totalCoinsBagText.text = value.ToString();
        }
        
        public void SetCoinResult(int value, int roomStartingCoins, int coinPurse, EquipmentType? equipmentWon = null, bool isBankrupt = false)
        {
            if (!isBankrupt)
            {
                _descriptionText.text = roomStartingCoins > coinPurse && value > 0
                    ? $"You recovered {value} coin{(value > 1 ? "s" : "")}"
                    : $"You have {(value > 0 ? $"won {value}" : value < 0 ? $"lost {Math.Abs(value)} " : "no granted ")} gold coins.";

                if (equipmentWon.HasValue)
                {
                    _descriptionText.text += $"\nYou have won one {equipmentWon.ToString()}";
                }
            }
            else 
            {
                _descriptionText.text = $"With the initial bet, you have lost more coins than all ones in your coin purse. \n\nNow you are bankrupt.";
            }
        }

        public void SetRoomResult(ActivityResultType activityResultType, MinigameResult? minigameResult = null)
        {
            // If hte player won and he was playing a minigame, show the result of the minigame
            if (activityResultType is ActivityResultType.PlayerVictory && minigameResult.HasValue)
            { 
                _backgroundImage.sprite = minigameResult switch
                {
                    MinigameResult.Win or _=> _backgroundImage_win, // Dummy
                    //MinigameResult.Win => _backgroundImage_win,
                    //MinigameResult.Lose => _backgroundImage_loseMinigame,
                    //MinigameResult.Tie or _=> _backgroundImage_tie,
                };

                _titleText.text = minigameResult switch
                {
                    MinigameResult.Win => "Congratulations",
                    MinigameResult.Tie or MinigameResult.Lose => "Room Completed",
                    _ => "Room Finished",
                };

                _continueButtonText.text = "Continue";
            }
            else
            { 
                _backgroundImage.sprite = activityResultType is ActivityResultType.PlayerVictory ? _backgroundImage_win : _backgroundImage_lose;
                _continueButtonText.text = activityResultType is ActivityResultType.PlayerVictory ? "Continue" : "Run Summary";
                _titleText.text = activityResultType is ActivityResultType.PlayerVictory ? "Congratulations" : "Defeat";
            }
        }
    }
}
