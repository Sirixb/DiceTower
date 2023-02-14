using _DiceTower.Scripts.DataClasses.SharedModels;
using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PixelCrushers.DialogueSystem;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using TMPro;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts {
    public class RockPaperScissorUI : MonoBehaviour {
        public float timeToWaitToFinishGame = 2f, rewardWaitTime = 1.5f;
        public TMP_Text titleText;
        public Image npcImage;
        public CanvasGroup canvasGroup;
        public PlayerOption[] playerChoiseButton;

        private bool m_isNPCFinished;
        private bool m_isMinigameFinished;
        private Dictionary<RockPaperScissorType, Sprite> m_gameSprites;
        private Dictionary<MinigameResult, (string _color, string _result)> m_colorsResult = new Dictionary<MinigameResult, (string _color, string _result)>() {
            [MinigameResult.Win] = ("green", "won"),
            [MinigameResult.Tie] = ("yellow", "tied"),
            [MinigameResult.Lose] = ("blue", "lost")
        };

        private const string RPC_ADDRESSABLE_KEY = "RockPaperScissorSprites";
        public void SetNPCSSprite(RockPaperScissorType _type) => npcImage.sprite = m_gameSprites[_type];

        public void Config(AssetsManager _assetsManager, MinigameController minigameController, Action<RockPaperScissorType> _setPlayerOption) {
            m_gameSprites = new Dictionary<RockPaperScissorType, Sprite>();
            canvasGroup.blocksRaycasts = true;
            Array.ForEach(playerChoiseButton, x => x.OptionButton.SetState(UISelectionState.Normal));

            // Show title fade when the view is opened
            minigameController.OnOpenView += () => titleText.LinealFade(minigameController.MinigameName);

            // Subscribe choise button according the RPS type
            for (int i = 0; i < playerChoiseButton.Length; i++) {
                var playerOption = playerChoiseButton[i];
                playerOption.OptionImage.sprite = _assetsManager.LoadSprite(RPC_ADDRESSABLE_KEY, playerOption.RockPaperScissorsType.ToString());
                playerOption.OptionButton.onClickEvent.AddListener(() => _setPlayerOption(playerOption.RockPaperScissorsType));

                m_gameSprites.Add(playerOption.RockPaperScissorsType, playerOption.OptionImage.sprite);
            }
        }

        public IEnumerator DisplayNPCPossibilities(float seconds, Action _requestNPCResult) {
            canvasGroup.blocksRaycasts = false;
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
            m_isMinigameFinished = true;
        }

        public IEnumerator DisplayReward(RockPaperScissorType _rpsResult, MinigameResult _minigameResult, MinigameRewardModel[] _minigameRewardModels, Action _onFinish) { 
            Debug.LogWarning($"<color={m_colorsResult[_minigameResult]._color}><b>Rock, Paper & Scissor</b> was {m_colorsResult[_minigameResult]._result}</color>");

            yield return new WaitUntil(() => m_isMinigameFinished);
            SetNPCSSprite(_rpsResult);

            titleText.LinealFade($"<color={m_colorsResult[_minigameResult]._color}><b>{_minigameResult}</b></color>", timeToWaitToFinishGame);
            yield return new WaitForSeconds(timeToWaitToFinishGame);

            foreach (var rewardModel in _minigameRewardModels) {
                if (rewardModel.Quantity > 0) { 
                    switch (rewardModel.RewardType) {
                        case RewardType.Currency:
                            DialogueManager.ShowAlert($"Coins:\n<b>+{rewardModel.Quantity}</b>", rewardWaitTime);
                            break;
                        case RewardType.Item:
                            DialogueManager.ShowAlert($"{rewardModel.itemType}:\n<b>{rewardModel.Quantity}</b>", rewardWaitTime);
                            break;
                    }
                    yield return new WaitForSeconds(rewardWaitTime);
                }
            }

            yield return new WaitForSeconds(timeToWaitToFinishGame);
            _onFinish?.Invoke();
        }

        [Serializable] public class PlayerOption {
            [field: SerializeField] public RockPaperScissorType RockPaperScissorsType { get; private set; }
            [field: SerializeField] public Image OptionImage { get; private set; }
            [field: SerializeField] public UIButton OptionButton { get; private set; }
        }
    }
}