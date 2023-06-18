using DiceTower.Minigames;
using System.Collections;
using UnityEngine;

namespace DiceTowerNew
{
    public class RockPaperScissorsController : MinigameController 
    {
        [SerializeField] private RockPaperScissorUI rockPaperScissorUI;

        public override MinigameType MinigameType => MinigameType.RockPaperScissor;
        protected override string MinigameUIView => "RockPaperScissor";

        /// <summary> Initializes the minigame with a given <paramref name="_minigameData"/> </summary>
        /// <param name="_minigameData">the minigame's data</param>
        public override void SetMinigame(MinigameData _minigameData) {
            base.SetMinigame(_minigameData);

            rockPaperScissorUI.Config(GameAssetsManager, SetPlayerRPSType);
        }

        public override void PlayMinigame()
        {
            rockPaperScissorUI.PlayGame();
        }

        private void SetPlayerRPSType(RockPaperScissorType result) 
        {
            ClientSender.ReqMinigameRPSPlayerDecision(result, _rpsResponse => 
            {
                if (_rpsResponse.Success is ErrorCode.Success)
                {
                    rockPaperScissorUI.DisplayNPCChoise(_rpsResponse, () =>
                    {
                        rockPaperScissorUI.DebugResult(_rpsResponse.MinigameResult);
                        ShowRewards(_rpsResponse);
                    });
                }
            });
        }

        private void ShowRewards(S2C_ReqMinigameRPS _rpsResponse) 
        {
            FinalizeMinigame(_rpsResponse.MinigameResult);
        }
    }
}