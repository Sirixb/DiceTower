using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RPS_ChoiceHand : MonoBehaviour
    {
        [field: SerializeField] public RockPaperScissorType RockPaperScissorsType { get; private set; }
        [SerializeField] private Image _choiseHandImage;
        [SerializeField] private UIButton _choiseHandButton;

        public void Configure(Sprite choiseHandSprite, Action<RockPaperScissorType> choiseHandButton = null) 
        {
            _choiseHandImage.sprite = choiseHandSprite;
            if (choiseHandButton is not null)
            {
                _choiseHandButton.onClickEvent.AddListener(() => choiseHandButton?.Invoke(RockPaperScissorsType));
            }
            else
            {
                _choiseHandButton.interactable = false;
            }
        }

        public void SetState(UISelectionState state)
        {
            _choiseHandButton.SetState(state);
        }
    }
}
