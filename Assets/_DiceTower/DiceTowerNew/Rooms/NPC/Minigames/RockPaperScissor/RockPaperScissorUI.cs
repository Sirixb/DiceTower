using DG.Tweening;
using Doozy.Runtime.UIManager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

        public Image confrontImage;

        public RPS_ChoiceHand playerFacingHand, enemyFacingHand;
        public RectTransform choiseHandFacingParent;

        private Dictionary<RockPaperScissorType, Sprite> m_gameSprites;
        private Action<RockPaperScissorType> _onDontAnswer;
        private Coroutine _timerCoroutine;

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
            timerObject?.gameObject.SetActive(false);
            layoutGroup?.gameObject.SetActive(false);
            confrontImage?.gameObject.SetActive(false);
            choiseHandFacingParent?.gameObject.SetActive(false);

            SetMinigameInteractable(false);
            if (playerChoises is not null and { Length: > 0 })
            { 
                Array.ForEach(playerChoises, x =>
                {
                    x.gameObject.SetActive(true);
                    x.SetState(UISelectionState.Disabled);
                });
            }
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
            AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_NPC_Clock);
            while (counter > 0)
            {
               if(counter == 2) { AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_NPC_Count_003); }
               else if(counter == 1) { AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_NPC_Count_002); }
                
                timerText.text = counter.ToString();
                yield return new WaitForSeconds(1);
                counter -= 1;
            }
            if(counter == 0) { AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_NPC_Count_001); }
            SetMinigameInteractable(false);
            _timerCoroutine = null;

            // If the player didn't choose a hand, the game will choose for him
            var rpsTypes = (RockPaperScissorType[])Enum.GetValues(typeof(RockPaperScissorType));
            _onDontAnswer?.Invoke(rpsTypes.MixUp()?.FirstOrDefault() ?? RockPaperScissorType.rock);
        }

        public async void DisplayNPCChoise(S2C_ReqMinigameRPS msg, Action onComplete) 
        {
            SetMinigameInteractable(false);
            layoutGroup.gameObject.SetActive(false);

            if (_timerCoroutine is not null)
            {
                StopCoroutine(_timerCoroutine);
                _timerCoroutine = null;
            }

            timerObject.gameObject.SetActive(false);
            confrontImage.gameObject.SetActive(true);

            await ShowHandFacing(msg.MinigameResult is MinigameResult.Win, msg.PlayerResultType, msg.NPCResultType);
            await Task.Delay(2000);

            ResetValues();
            onComplete?.Invoke();
        }

        public async Task ShowHandFacing(bool playerWon, RockPaperScissorType playerHandType, RockPaperScissorType npcHandType)
        {
            choiseHandFacingParent.gameObject.SetActive(true);

            playerFacingHand.MoveToStartingPosition();
            enemyFacingHand.MoveToStartingPosition();

            playerFacingHand.gameObject.SetActive(true);
            enemyFacingHand.gameObject.SetActive(true);

            playerFacingHand.Configure(m_gameSprites[playerHandType]);
            enemyFacingHand.Configure(m_gameSprites[npcHandType]);

            await Task.Delay(1000);

            confrontImage.gameObject.SetActive(false);

            var playerDieRectTransform = (RectTransform)playerFacingHand.transform;
            var enemyDieRectTransform = (RectTransform)enemyFacingHand.transform;

            playerDieRectTransform.pivot = enemyDieRectTransform.pivot = Vector2.one * 0.5f;

            await Task.Delay(1000);

            var playerMove = playerDieRectTransform.DOMove(choiseHandFacingParent.position, 0.25f);
            var enemyMove = enemyDieRectTransform.DOMove(choiseHandFacingParent.position, 0.25f);

            playerMove.onComplete += () =>
            {
                if (playerWon)
                {
                    playerDieRectTransform.DOShakeScale(1f);
                }
                else
                {
                    playerDieRectTransform.gameObject.SetActive(false);
                }
                AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Combat_DiceEffect); 
            };

            enemyMove.onComplete += () =>
            {
                if (!playerWon)
                {
                    enemyDieRectTransform.DOShakeScale(1f);
                }
                else
                {
                    enemyDieRectTransform.gameObject.SetActive(false);
                }
            };

            // TODO: Upgrade awaiter
            // Wait until the completation event is finish
            while (playerMove.IsActive() && !playerMove.IsComplete())
            {
                await Task.Yield();
            }
        }

        public void HideDiceFacing()
        {
            choiseHandFacingParent.gameObject.SetActive(false);
            playerFacingHand.gameObject.SetActive(false);
            enemyFacingHand.gameObject.SetActive(false);
        }
    }
}