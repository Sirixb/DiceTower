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

        [SerializeField] private Image _backgroundImage, _iconImage;
        [SerializeField] private Sprite _backgroundImage_win, _backgroundImage_lose, _backgroundImage_loseMinigame, _backgroundImage_tie;
        [SerializeField] private UIButton _onContinueButton;
        [SerializeField] private GameObject _iconBag, _iconItem;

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
            _coinPurseText.text = $"{(value > 0 ? $"These are your Rewards!" : value < 0 ? $"You have lost your {MathF.Abs(value)} gold coin bet" : "Your neither won \n nor lost coins")}";
            Debug.LogError($"from bet coins {value}");

        }
        
        public void SetCoinPurseTotal(int value)
        {
            //_totalCoinsBagText.text = value.ToString();
            _totalCoinsBagText.text = $"{(value > 0 ? $"+" : value < 0 ? $"" : "")}{value}";
        }
        
        public void SetCoinResult(int value, int roomStartingCoins, int coinPurse, EquipmentType? equipmentWon = null, bool isBankrupt = false, RewardInfo[] rewards = null, GameAssetsManager gameAssetsManager = null)
        {
            //Won rewards
            if (rewards?.Length > 0)
            {
                //_descriptionText.text += $"\nYou have won equipment";
                if (gameAssetsManager != null)
                {
                    _iconImage.sprite = gameAssetsManager.LoadSprite(Consts.IDs.Sprite.UpgradeIconsContainer, Consts.IDs.Sprite.GetRewardSpriteID(rewards[0]));
                }               
                _iconBag.SetActive(false);
                _iconItem.SetActive(true);

                _backgroundImage.sprite = _backgroundImage_win;
                _titleText.text = "Congratulations";
                _coinPurseText.text = "These are your Rewards!";
            }
            else
            {
                _iconBag.SetActive(true);
                _iconItem.SetActive(false);
            }

            //_descriptionText.text = $"{(value > 0 ? $"These are your Rewards!" : value < 0 ? $"You lost your {MathF.Abs(value)} gold coin bet" : "Your neither won \n nor lost coins")}";

            if (!isBankrupt)
            {
                Debug.LogError($"from coin result {value}");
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

        public void SetRoomResult(ActivityResultType activityResultType, int value, MinigameResult? minigameResult = null)
        {
            bool isPlayerWin = value >= 0;
            _backgroundImage.sprite = isPlayerWin ? (value > 0 ? _backgroundImage_win : _backgroundImage_tie) : _backgroundImage_tie;
            _titleText.text = isPlayerWin ? (value > 0 ? "Congratulations" : "Room Completed") : "Room Completed";

            // If hte player won and he was playing a minigame, show the result of the minigame
            if (activityResultType is ActivityResultType.PlayerVictory && minigameResult.HasValue)
            {
                //_backgroundImage.sprite = minigameResult switch
                //{
                //    MinigameResult.Win => _backgroundImage_win, // Dummy
                //    MinigameResult.Win => _backgroundImage_win,
                //    MinigameResult.Lose => _backgroundImage_loseMinigame,
                //    MinigameResult.Tie or _=> _backgroundImage_tie,
                //};

                //_titleText.text = minigameResult switch
                //{
                //    MinigameResult.Win => "Congratulations",
                //    MinigameResult.Tie or MinigameResult.Lose => "Room Completed",
                //    _ => "Room Finished",
                //};

                _continueButtonText.text = "Continue";
            }
            else
            { 
                //_backgroundImage.sprite = activityResultType is ActivityResultType.PlayerVictory ? _backgroundImage_win : _backgroundImage_lose;
                _continueButtonText.text = activityResultType is ActivityResultType.PlayerVictory ? "Continue" : "Continue";
                //_titleText.text = activityResultType is ActivityResultType.PlayerVictory ? "Congratulations" : "Defeat";
            }
        }
    }
}
