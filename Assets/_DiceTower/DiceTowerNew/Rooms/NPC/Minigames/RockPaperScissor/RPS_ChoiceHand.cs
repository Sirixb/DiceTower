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
        private Vector2 _startingPosition, _startingPivot;

        private void Awake()
        {
            _startingPivot = (transform as RectTransform).pivot;
            _startingPosition = transform.position;
        }

        public void Configure(Sprite choiseHandSprite, Action<RockPaperScissorType> choiseHandButton = null) 
        {
            _choiseHandImage.sprite = choiseHandSprite;
            if (choiseHandButton is not null)
            {
                _choiseHandButton.onClickEvent.AddListener(() => {
                    choiseHandButton?.Invoke(RockPaperScissorsType);
                    AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_NPC_Select);
                });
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

        public void MoveToStartingPosition()
        { 
            (transform as RectTransform).pivot = _startingPivot;
            transform.position = _startingPosition;
        }
    }
}
