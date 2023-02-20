using System;
using System.Collections;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames.TilesAndTraps;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using Doozy.Runtime.UIManager.Components;
using PixelCrushers.DialogueSystem;
using Timba.Patterns;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class TilesAnsTrapsUI : MinigameUI {
        [SerializeField] private TileUI[] options;

        [SerializeField] private Color darkColor;
        [SerializeField] private Color lightColor;
        
        public event Action<int> OnTileSelected;

        protected override string SPRITE_CONTAINER_ADDRESSABLE_KEY => "TrapSprites";

        /// <summary> Get the services </summary>
        public override void Config(MinigameController minigameController) {
            base.Config(minigameController);

            for (int i = 0; i < options.Length; i++) {
                var index = i;
                options[i].Button.onClickEvent.AddListener(() => SelectTile(index));
            }
        }

        /// <summary> [Button Called] Activates the tile selected </summary>
        /// <param name="option">The option to be selected</param>
        public void SelectTile(int option) => OnTileSelected?.Invoke(option);

        /// <summary> Displays the results of the TrapFloor </summary>
        /// <param name="floor">The TrapFloor to be displayed</param>
        /// <param name="message">The message to be displayed</param>
        public IEnumerator DisplayReward(TrapFloor floor, string _minigameName, MinigameResult _minigameResult, MinigameRewardModel[] _minigameRewardModels, Action _onFinish = null, string _customTitleMessage = null) {
            SetMinigameInteractable(false);

            if (floor?.Traps == null || floor.Traps.Length != options.Length) 
                yield break;

            for (int i = 0; i < options.Length; i++)
                options[i].SetResult(
                    m_assetsManager.LoadSprite(
                        SPRITE_CONTAINER_ADDRESSABLE_KEY, 
                        floor.Traps[i].ToString(), 
                        false));

            yield return base.DisplayReward(_minigameName, _minigameResult, _minigameRewardModels, _onFinish, _customTitleMessage);
        }

        /// <summary> Cleans the options </summary>
        /// <param name="step">The step of the cleaning</param>
        public void CleanOption(int step)  {
            for (int i = 0; i < options.Length; i++) {
                options[i].Clean();
                bool isDark = step % 2 == 0 ? i % 2 != 0 : i % 2 == 0;
                Color color = isDark ? darkColor : lightColor;
                options[i].SetColor(color);
            }

            SetMinigameInteractable(true);
        }

        public void RemoveOnTileSelectedListeners() => OnTileSelected = null;

        [Serializable]
        public class TrapLevelPosition {
            public GameObject[] trapPositions;
        }
    }
}