using _DiceTower.Scripts.DataClasses.SharedModels;
using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class the_straw_warriorsUI : MonoBehaviour
    {
        private Dictionary<the_straw_warriorsType, Sprite> m_gameSprites;
      
        public CanvasGroup canvasGroup;
        public PlayerOption[] m_playerChoiseButton;

        private const string RPC_ADDRESSABLE_KEY = "TheStrawWarriors";

        public void Config(AssetsManager _assetsManager, Action<int> _setPlayerOption)
        {
            
            m_gameSprites = new Dictionary<the_straw_warriorsType, Sprite>();
            canvasGroup.blocksRaycasts = true;
            Array.ForEach(m_playerChoiseButton, x => x.OptionButton.SetState(UISelectionState.Normal));

            var normalWarriorSprite = _assetsManager.LoadSprite(RPC_ADDRESSABLE_KEY, "StrawWarrior_Normal");
            var pressedWarriorSprite = _assetsManager.LoadSprite(RPC_ADDRESSABLE_KEY, "StrawWarrior_Pressed");

            for (int i = 0; i < m_playerChoiseButton.Length; i++)
            {
                
                var playerOption = m_playerChoiseButton[i];
                playerOption.OptionImage.sprite = normalWarriorSprite;
                playerOption.SetBomb();

                var pressedSpriteState = playerOption.OptionButton.spriteState;
                pressedSpriteState.pressedSprite = pressedWarriorSprite;

                var index = i;

                playerOption.OptionButton.onClickEvent.AddListener(() => _setPlayerOption?.Invoke(index));
                playerOption.OptionButton.spriteState = pressedSpriteState;


                m_gameSprites.Add(playerOption.the_straw_warriorsType, playerOption.OptionImage.sprite);
            }
           
        }


        [Serializable]
        public class PlayerOption
        {
            public bool IsBombIn { get; private set; }
            [field: SerializeField] public the_straw_warriorsType the_straw_warriorsType { get; private set; }
            [field: SerializeField] public Image OptionImage { get; private set; }
            [field: SerializeField] public UIButton OptionButton { get; private set; }

            public void SetBomb() => IsBombIn = true; 
                
        }
    }
}
