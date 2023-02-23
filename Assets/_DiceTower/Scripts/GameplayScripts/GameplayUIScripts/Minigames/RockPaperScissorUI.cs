using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames {
    public class RockPaperScissorUI : MinigameUI {
        public Image npcImage;
        public PlayerOption[] playerChoiseButton;

        private bool m_isNPCFinished;
        private Dictionary<RockPaperScissorType, Sprite> m_gameSprites;

        public bool IsAnimationFinished { get; private set; }
        protected override string SPRITE_CONTAINER_ADDRESSABLE_KEY => "RockPaperScissorSprites";

        public void SetNPCSSprite(RockPaperScissorType _type) => npcImage.sprite = m_gameSprites[_type];

        public void Config(MinigameController minigameController, Action<RockPaperScissorType> _setPlayerOption) {
            base.Config(minigameController);
            Array.ForEach(playerChoiseButton, x => x.OptionButton.SetState(UISelectionState.Normal));

            // Subscribe choise button according the RPS type
            m_gameSprites = new Dictionary<RockPaperScissorType, Sprite>();
            for (int i = 0; i < playerChoiseButton.Length; i++) {
                var playerOption = playerChoiseButton[i];
                playerOption.OptionImage.sprite = m_assetsManager.LoadSprite(SPRITE_CONTAINER_ADDRESSABLE_KEY, playerOption.RockPaperScissorsType.ToString());
                playerOption.OptionButton.onClickEvent.AddListener(() => _setPlayerOption(playerOption.RockPaperScissorsType));

                m_gameSprites.Add(playerOption.RockPaperScissorsType, playerOption.OptionImage.sprite);
            }
        }

        public IEnumerator DisplayNPCPossibilities(float seconds, Action _requestNPCResult) {
            SetMinigameInteractable(false);
            Array.ForEach(playerChoiseButton, x => x.OptionButton.SetState(UISelectionState.Disabled));

            _requestNPCResult += () => m_isNPCFinished = true;
            _requestNPCResult?.Invoke();

            float speed = 0.1f;
            int Imageconter = 0;
            while (seconds > 0 || !m_isNPCFinished) {
                seconds -= speed;
                Imageconter++;
                if (Imageconter >= m_gameSprites.Count) Imageconter = 0;

                SetNPCSSprite(m_gameSprites.Keys.ToArray()[Imageconter]);
                yield return new WaitForSeconds(speed);
            }
            IsAnimationFinished = true;
        }

        [Serializable] public class PlayerOption {
            [field: SerializeField] public RockPaperScissorType RockPaperScissorsType { get; private set; }
            [field: SerializeField] public Image OptionImage { get; private set; }
            [field: SerializeField] public UIButton OptionButton { get; private set; }
        }
    }
}