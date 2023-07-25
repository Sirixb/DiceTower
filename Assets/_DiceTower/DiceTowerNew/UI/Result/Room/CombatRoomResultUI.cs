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
        [SerializeField] private GameObject _iconBag, _iconItem;

        [SerializeField] private Image _backgroundImage, _iconImage;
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
            //_coinPurseText.text = $"{(value > 0 ? $"These are your Rewards!" : $"You lost your whole life")}";
        }

        public void SetCoinPurseTotal(int value)
        {
            _totalCoinsBagText.text = $"{(value > 0 ? $"+":value < 0 ? $"":"")}{value}";
        }
        
        public void SetCoinResult(int value, bool wonRewards = false, RewardInfo[] rewards = null ,GameAssetsManager gameAssetsManager = null)
        {
            //_descriptionText.text = $"You have {(value > 0 ? $"won {value}" : value < 0 ? $"lost {Math.Abs(value)} " : "no granted ")} gold coins.";
            _coinPurseText.text = $"{(value > 0 || wonRewards ? $"These are your Rewards!" : value < 0 ? $"You lost your whole life" : "no granted")}";

            if (wonRewards)
            {
                //_descriptionText.text += $"\nYou have won equipment";
                if (gameAssetsManager != null)
                {
                    _iconImage.sprite = gameAssetsManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, Consts.IDs.Sprite.GetRewardSpriteID(rewards[0]));
                }
                _iconBag.SetActive(false);
                _iconItem.SetActive(true);
            }
            else
            {
                _iconBag.SetActive(true);
                _iconItem.SetActive(false);
            }
        }

        bool isDefeatSound = false; //This variable is to prevent the defeat sound from playing twice in a row since for some reason this function is called twice when the player loses. (SetWin)
        public void SetWin(bool isPlayerWin, int value, bool wonRewards)
        {
            _backgroundImage.sprite = isPlayerWin ? (value > 0 || wonRewards ? _backgroundImage_win : _background_middle) : _backgroundImage_lose;
            if (isPlayerWin)
            {
                // Validate if combat is with a end boss for play sound victory to tower or room only
                if(this.transform.parent.parent.parent.name.ToLower().Contains("boss"))
                {
                    AudioManager.PlaySound(Consts.IDs.Audio.MusicClip.MX_Stinger_WinRun);
                }
                else
                {
                    AudioManager.PlaySound(Consts.IDs.Audio.UIClip.BigPopupWindow);
                }
            }
            else
            {
                //if(!isEndRun &&)
                if(!isDefeatSound)
                {
                    isDefeatSound = true;
                    //AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_RoomCompletedLoss);
                    AudioManager.PlaySound(Consts.IDs.Audio.MusicClip.MX_Stinger_LoseRun);
                }
            }

            _continueButtonText.text = isPlayerWin ? "Continue" : "Continue";
            _titleText.text = isPlayerWin ? (value > 0 || wonRewards ? "Congratulations" : "Room completed") : "Defeat";
            _warpText.yCurveScaling = isPlayerWin ? 30 : 52;
            _warpText.WarpText();
        }
    }
}
