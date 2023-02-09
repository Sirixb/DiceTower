using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using System.Collections.Generic;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;

namespace _DiceTower.Scripts.GameplayScripts {
    public class RockPaperScissorsController : MinigameController {
        [SerializeField] private RockPaperScissorUI m_rockPaperScissorUI;

        private RockPaperScissorModel m_rockPaperScissorModel;
        private int victoryCounter, DefeatedCounter, tieCounter;
        private int npcRPSCounter;
        private int playerRPSCounter;

        private Dictionary<MinigameResult, (string _color, string _result)> m_colorsResult = new Dictionary<MinigameResult, (string _color, string _result)>() {
            [MinigameResult.Win] = ("green", "won"),
            [MinigameResult.Tie] = ("yellow", "tied"),
            [MinigameResult.Lose] = ("blue", "lost")
        };

        public override MinigameType MinigameType => MinigameType.RockPaperScissor;
        protected override string MinigameUIView => "RockPaperScissor";

        public override void SetMinigame(MinigameData _minigameData) {
            base.SetMinigame(_minigameData);

            m_rockPaperScissorModel = _minigameData.rockPaperScissorModel;
            m_rockPaperScissorUI.Config(m_assetManager, SetPlayer);
        }

        public void CalculteMatchResult() {
            var minigameResult = MinigameResult.Indeterminated;
            if (npcRPSCounter == playerRPSCounter) {
                tieCounter += 1;
                minigameResult = MinigameResult.Tie;
            }
            else if (AddYSubstract(npcRPSCounter, 1) == playerRPSCounter) {
                victoryCounter += 1;
                minigameResult = MinigameResult.Win;
            } 
            else if (AddYSubstract(npcRPSCounter, -1) == playerRPSCounter) {
                DefeatedCounter += 1;
                minigameResult = MinigameResult.Lose;
            }
            Debug.LogWarning($"<color={m_colorsResult[minigameResult]._color}><b>Rock, Paper & Scissor</b> was {m_colorsResult[minigameResult]._result}</color>");

            FinalizeMinigame(minigameResult);
        }

        public int AddYSubstract(int value, int addition) {
            value = value + addition;
            if (value > 2) {
                value = 0;
            }
            if (value < 0) {
                value = 2;
            }
            return value;
        }

        private void SetPlayer(RockPaperScissorType result) {
            playerRPSCounter = (int)result;
            StartCoroutine(m_rockPaperScissorUI.Contar(
                m_rockPaperScissorModel.duration,
                npcRPSCounter, 
                CalculteMatchResult));
        }

        /// <summary> [Deprecated] the game is automatacally started when the view is enabled </summary>
        public override void PlayMinigame() { }
    }
}