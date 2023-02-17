using _DiceTower.Scripts.DataClasses.SharedModels;
using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class TheStrawWarriorsUI : MonoBehaviour
    {
        //private Dictionary<the_straw_warriorsType, Sprite> m_gameSprites;
        public UIButton confirmButton;
        public CanvasGroup canvasGroup;
        public PlayerOption[] m_playerChoiseButton;
        private Sprite normalWarriorSprite, pressedWarriorSprite, burstWarriorSprite;

        private const string TSW_ADDRESSABLE_KEY = "TheStrawWarriors";

        public void Config(AssetsManager _assetsManager, Action<int> _setPlayerOption, Action _onComfirmPlayer)
        { 
           // m_gameSprites = new Dictionary<the_straw_warriorsType, Sprite>();
            canvasGroup.blocksRaycasts = true;
            Array.ForEach(m_playerChoiseButton, x => x.OptionButton.SetState(UISelectionState.Normal));

            normalWarriorSprite = _assetsManager.LoadSprite(TSW_ADDRESSABLE_KEY, "StrawWarrior_Normal");
            pressedWarriorSprite = _assetsManager.LoadSprite(TSW_ADDRESSABLE_KEY, "StrawWarrior_Pressed");
            burstWarriorSprite = _assetsManager.LoadSprite(TSW_ADDRESSABLE_KEY, "StrawWarrior_Burst");
            var bombIndex = Random.Range(0, m_playerChoiseButton.Length);
            for (int i = 0; i < m_playerChoiseButton.Length; i++)
            {
                var playerOption = m_playerChoiseButton[i];
                playerOption.OptionImage.sprite = normalWarriorSprite;
                if (i == bombIndex)
                {
                    playerOption.SetAsBomb();               
                }

                var index = i;
                playerOption.OptionButton.onClickEvent.AddListener(() => _setPlayerOption?.Invoke(index));
            }

            confirmButton.onClickEvent.AddListener(() => _onComfirmPlayer());
        }

        public PlayerOption GetPlayerOption(int _index )
        {
            if (m_playerChoiseButton == null || m_playerChoiseButton.Length == 0)
            {
                Debug.LogWarning("The playerOptions array is null or empty");
                return null;
            }
            else if (_index>=m_playerChoiseButton.Length)
            {
                Debug.LogWarning($"The playerChoiseButton array exceed the length{_index}");
                return null;
            }
            return m_playerChoiseButton[_index];
        }

        public void ChangeWarriorSprite(PlayerOption _playerOption, bool _isPressed)
        {
            _playerOption.OptionImage.sprite = _isPressed ? pressedWarriorSprite : normalWarriorSprite;
        }
        public void BurstWarriorSprite(PlayerOption[] _selectedPlayerOptions)
        {
            var selectedBombOption = _selectedPlayerOptions.FirstOrDefault(_option => _option.IsBombIn);
            if (selectedBombOption!=null)
            {
                selectedBombOption.OptionImage.sprite = burstWarriorSprite;
            }
        }


        [Serializable]
        public class PlayerOption
        {
            [field: SerializeField]  public bool IsBombIn { get; private set; }
           // [field: SerializeField] public the_straw_warriorsType the_straw_warriorsType { get; private set; }
            [field: SerializeField] public Image OptionImage { get; private set; }
            [field: SerializeField] public UIButton OptionButton { get; private set; }

            public void SetAsBomb() => IsBombIn = true; 
                
        }
    }
}
