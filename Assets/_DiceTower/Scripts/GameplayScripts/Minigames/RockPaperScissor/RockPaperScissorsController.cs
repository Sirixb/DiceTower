using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using System.Collections.Generic;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;

namespace _DiceTower.Scripts.GameplayScripts {
    public class RockPaperScissorsController : MinigameController {
        [SerializeField] private RockPaperScissorUI m_rockPaperScissorUI;
        private RockPaperScissorModel m_rockPaperScissorModel;

        public override MinigameType MinigameType => MinigameType.RockPaperScissor;
        protected override string MinigameUIView => "RockPaperScissor";
        /// <summary>
        /// Initializes the minigame with a given <paramref name="_minigameData"/>
        /// </summary>
        /// <param name="_minigameData">the minigame's data</param>
        public override void SetMinigame(MinigameData _minigameData) {
            base.SetMinigame(_minigameData);

            m_rockPaperScissorModel = _minigameData.rockPaperScissorModel;
            m_rockPaperScissorUI.Config(m_assetManager, this, SetPlayerRPSType);

            #region SetMinigame - Internal
            void SetPlayerRPSType(RockPaperScissorType result) =>
                StartCoroutine(m_rockPaperScissorUI.DisplayNPCPossibilities(
                    m_rockPaperScissorModel.duration,
                    () => m_requestHandler.SendRequest<RPSResponse>(
                        "RPSRequest",
                        new Dictionary<string, object>() { ["playerSelection"] = result },
                        _rpsResponse => {
                            StartCoroutine(m_rockPaperScissorUI.DisplayReward(
                                _rpsResponse.NPCResultType,
                                _rpsResponse.MinigameResult,
                                _rpsResponse.minigameRewardModels,
                                () => FinalizeMinigame(_rpsResponse.MinigameResult)));
                        })));
            #endregion SetMinigame - Internal
        }

        /// <summary> [Deprecated] the game is automatacally started when the view is enabled </summary>
        public override void PlayMinigame() { }
    }
}