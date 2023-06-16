using Doozy.Runtime.UIManager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RockPaperScissorUI : MinigameUI
    {
        public RPSPopUp RPSPopUp;
        public GameObject timerObject;
        public TMP_Text timerText;

        public HorizontalLayoutGroup layoutGroup;
        public RPS_ChoiceHand[] playerChoises;

        public RPS_ChoiceHand npcChoiseHand;
        public Image confrontImage;

        private Dictionary<RockPaperScissorType, Sprite> m_gameSprites;
        private Action<RockPaperScissorType> _onDontAnswer;
        private Coroutine _timerCoroutine;
        private RockPaperScissorType _selectedPlayerHand;

        protected override string SPRITE_CONTAINER_ADDRESSABLE_KEY => "RockPaperScissorSprites";

        public void Config(GameAssetsManager gameAssetsManager, Action<RockPaperScissorType> _setPlayerOption) 
        {
            base.Config(gameAssetsManager);
            ResetValues();

            _onDontAnswer = _setPlayerOption;

            // Subscribe choise button according the RPS type
            m_gameSprites = new Dictionary<RockPaperScissorType, Sprite>();
            for (int i = 0; i < playerChoises.Length; i++) {
                var playerHandChoise = playerChoises[i];
                var choiseSprite = _gameAssetsManager.LoadSprite(SPRITE_CONTAINER_ADDRESSABLE_KEY, playerHandChoise.RockPaperScissorsType.ToString());

                playerHandChoise.Configure(
                    choiseSprite,
                    _setPlayerOption);

                m_gameSprites.Add(playerHandChoise.RockPaperScissorsType, choiseSprite);
            }
        }

        private void ResetValues()
        {
            _timerCoroutine = null;
            timerObject.gameObject.SetActive(false);
            npcChoiseHand.gameObject.SetActive(false);
            layoutGroup.gameObject.SetActive(false);
            confrontImage.gameObject.SetActive(false);

            SetMinigameInteractable(false);
            Array.ForEach(playerChoises, x =>
            {
                x.gameObject.SetActive(true);
                x.SetState(UISelectionState.Disabled);
            });
        }

        public void PlayGame()
        {
            SetMinigameInteractable(true);
            RPSPopUp.Configure();
            RPSPopUp.SubscribeOnHidePopUp(() =>
            {
                layoutGroup.gameObject.SetActive(true);
                Array.ForEach(playerChoises, x => x.SetState(UISelectionState.Normal));
                _timerCoroutine = StartCoroutine(StartCountDown());
            });

            RPSPopUp.Show();
        }

        private IEnumerator StartCountDown()
        {
            // Block the possiblity to choose another the hand
            SetMinigameInteractable(true);
            timerObject.gameObject.SetActive(true);

            var counter = Consts.WaitToShowRPSHand;
            while (counter > 0)
            {
                timerText.text = counter.ToString();
                yield return new WaitForSeconds(1);
                counter -= 1;
            }
            SetMinigameInteractable(false);
            _timerCoroutine = null;

            // If the player didn't choose a hand, the game will choose for him
            var rpsTypes = (RockPaperScissorType[])Enum.GetValues(typeof(RockPaperScissorType));
            _onDontAnswer?.Invoke(rpsTypes.MixUp()?.FirstOrDefault() ?? RockPaperScissorType.rock);
        }

        public IEnumerator DisplayNPCChoise(RockPaperScissorType rockPaperScissorType, Action onComplete) 
        {
            playerChoises
                ?.Where(x => x.RockPaperScissorsType != _selectedPlayerHand)
                ?.ToList()
                ?.ForEach(x => x.gameObject.SetActive(false));

            SetMinigameInteractable(false);

            LayoutRebuilder.ForceRebuildLayoutImmediate(layoutGroup.GetComponent<RectTransform>());

            if (_timerCoroutine is not null)
            {
                StopCoroutine(_timerCoroutine);
                _timerCoroutine = null;
            }

            timerObject.gameObject.SetActive(false);
            confrontImage.gameObject.SetActive(true);
            SetNPCSResult(rockPaperScissorType);

            yield return new WaitForSeconds(1);
            confrontImage.gameObject.SetActive(false);
            
            onComplete?.Invoke();
        }

        private void SetNPCSResult(RockPaperScissorType _type)
        { 
            confrontImage.gameObject.SetActive(false);
            npcChoiseHand.gameObject.SetActive(true);
            npcChoiseHand.Configure(m_gameSprites[_type]);
        }
    }
}