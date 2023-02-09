using _DiceTower.Scripts.DataClasses.SharedModels;
using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts {
    public class RockPaperScissorUI : MonoBehaviour {
        private Dictionary<RockPaperScissorType, Sprite> m_gameSprites;
        public Image npcImage;
        public CanvasGroup canvasGroup;
        public PlayerOption[] m_playerChoiseButton;

        private const string RPC_ADDRESSABLE_KEY = "RockPaperScissorSprites";

        public void SetNPCSSprite(int _index) => npcImage.sprite = m_gameSprites[(RockPaperScissorType)_index];

        public void Config(AssetsManager _assetsManager, Action<RockPaperScissorType> _setPlayerOption) {
            m_gameSprites = new Dictionary<RockPaperScissorType, Sprite>();
            canvasGroup.blocksRaycasts = true;
            Array.ForEach(m_playerChoiseButton, x => x.OptionButton.SetState(UISelectionState.Normal));

            for (int i = 0; i < m_playerChoiseButton.Length; i++) {
                var playerOption = m_playerChoiseButton[i];
                playerOption.OptionImage.sprite = _assetsManager.LoadSprite(RPC_ADDRESSABLE_KEY, playerOption.RockPaperScissorsType.ToString());
                playerOption.OptionButton.onClickEvent.AddListener(() => _setPlayerOption(playerOption.RockPaperScissorsType));

                m_gameSprites.Add(playerOption.RockPaperScissorsType, playerOption.OptionImage.sprite);
            }
        }

        public IEnumerator Contar(float seconds, int npcRPSCounter, Action _onCountEnd) {
            canvasGroup.blocksRaycasts = false;
            Array.ForEach(m_playerChoiseButton, x => x.OptionButton.SetState(UISelectionState.Disabled)); 

            float speed = 0.1f;
            int Imageconter = 0;
            while (seconds > 0) {
                seconds -= speed;
                Imageconter++;
                if (Imageconter >= m_gameSprites.Count) {
                    Imageconter = 0;
                }
                SetNPCSSprite(Imageconter);
                yield return new WaitForSeconds(speed);
            }
            SetNPCSSprite(npcRPSCounter);
            _onCountEnd?.Invoke();
        }

        [Serializable] public class PlayerOption {
            [field: SerializeField] public RockPaperScissorType RockPaperScissorsType { get; private set; }
            [field: SerializeField] public Image OptionImage { get; private set; }
            [field: SerializeField] public UIButton OptionButton { get; private set; }
        }
    }
}