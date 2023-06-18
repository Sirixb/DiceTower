using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class MinigameUI : MonoBehaviour
    {
        [SerializeField] protected float timeToWaitToFinishGame = 2f, rewardWaitTime = 1.5f;
        [SerializeField] protected CanvasGroup canvasGroup;

        protected GameAssetsManager _gameAssetsManager;
        protected Dictionary<MinigameResult, (string _color, string _result)> m_colorsResult = new Dictionary<MinigameResult, (string _color, string _result)>()
        {
            [MinigameResult.Win] = ("green", "won"),
            [MinigameResult.Tie] = ("yellow", "tied"),
            [MinigameResult.Lose] = ("blue", "lost"),
            [MinigameResult.Indeterminated] = ("white", "indeterminated")
        };
        protected abstract string SPRITE_CONTAINER_ADDRESSABLE_KEY { get; }

        public virtual void Config(GameAssetsManager assetManager)
        {
            _gameAssetsManager = assetManager;
            canvasGroup.alpha = 1;
            SetMinigameInteractable(true);
        }

        public void SetMinigameInteractable(bool isInteractable)
        {
            canvasGroup.interactable = canvasGroup.blocksRaycasts = isInteractable;
        }

        public string SetColorByResult(string message, MinigameResult minigameResult)
        { 
           return $"<color={m_colorsResult[minigameResult]._color}>{message}</color>";
        }

        public void DebugResult(MinigameResult minigameResult)
        {
            Debug.Log(SetColorByResult($"The player {minigameResult} the minigame", minigameResult));
        }
    }
}