using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using PixelCrushers.DialogueSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames {
    public abstract class MinigameUI : MonoBehaviour {
        [SerializeField] protected float timeToWaitToFinishGame = 2f, rewardWaitTime = 1.5f;
        [SerializeField] protected CanvasGroup canvasGroup;
        [SerializeField] protected TMP_Text titleText;
        
        protected AssetsManager m_assetsManager;
        protected Dictionary<MinigameResult, (string _color, string _result)> m_colorsResult = new Dictionary<MinigameResult, (string _color, string _result)>() {
            [MinigameResult.Win] = ("green", "won"),
            [MinigameResult.Tie] = ("yellow", "tied"),
            [MinigameResult.Lose] = ("blue", "lost"),
            [MinigameResult.Indeterminated] = ("white", "indeterminated")
        };

        protected abstract string SPRITE_CONTAINER_ADDRESSABLE_KEY { get; }

        protected virtual void Awake() => m_assetsManager = ServiceLocator.Instance.GetService<AssetsManager>();

        public virtual void Config(MinigameController minigameController) {
            SetMinigameInteractable(true);

            // Show title fade when the view is opened
            minigameController.OnOpenView += () => titleText.LinealFade(minigameController.MinigameName);
        }

        public IEnumerator DisplayReward(string _minigameName, MinigameResult _minigameResult, MinigameRewardModel[] _minigameRewardModels, Action _onFinish = null, string _customTitleMessage = null) 
        {
            var message = _customTitleMessage ?? SetColorByResult($"<b>{_minigameName}</b> was {m_colorsResult[_minigameResult]._result}", _minigameResult);
            Debug.LogWarning(message);

            // Make a lineal fade to show the game result
            titleText.LinealFade(message, timeToWaitToFinishGame);
            yield return new WaitForSeconds(timeToWaitToFinishGame);

            // Only if the player won, show the rewards
            if (_minigameResult == MinigameResult.Win)
                foreach (var rewardModel in _minigameRewardModels)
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

            yield return new WaitForSeconds(timeToWaitToFinishGame);
            _onFinish?.Invoke();
        }

        public string SetColorByResult(string _message, MinigameResult _minigameResult) =>
            $"<color={m_colorsResult[_minigameResult]._color}>{_message}</color>";

        public void SetMinigameInteractable(bool _isInteractable) =>
            canvasGroup.interactable = canvasGroup.blocksRaycasts = _isInteractable;
    }
}