using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames;
using _DiceTower.Scripts.GameplayScripts.Rooms;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;
using static _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames.TilesAnsTrapsUI;

namespace _DiceTower.Scripts.GameplayScripts.Minigames {
    public class TilesAndTrapsController : MinigameController {
        [SerializeField] private TilesAnsTrapsUI tilesAndTrapsUI;
        private TilesAndTrapsModel m_tilesAndTrapsModel;

        private int _step = 0;
        private int _currentTile = 0;

        [SerializeField] private GameObject cells;
        [SerializeField] private GameObject startPosition;
        [SerializeField] private GameObject endPosition;
        [SerializeField] public TrapLevelPosition[] trapCells;

        private CharacterController m_characterController;

        public override MinigameType MinigameType => MinigameType.TilesAndTraps;
        protected override string MinigameUIView => "TilesAndTraps";

        /// <summary> Initializes the minigame with a given <paramref name="_minigameData"/> </summary>
        /// <param name="_minigameData">the minigame's data</param>
        public override void SetMinigame(MinigameData _minigameData) {
            base.SetMinigame(_minigameData);

            m_tilesAndTrapsModel = _minigameData.tileAndTrapsModel;
            tilesAndTrapsUI.Config(this);

            tilesAndTrapsUI.RemoveOnTileSelectedListeners();
            tilesAndTrapsUI.OnTileSelected += MovePlayerTile;

            // TODO: its necesary to define the initial step if the player played before and move the character over some tile
            _step = 0;

            CleanUI();
            cells.SetActive(true);

            #region SetMinigame - Internal
            // Moves the player to a selected tile and send a request
            void MovePlayerTile(int selectedTile) {
                _currentTile = selectedTile;
                m_requestHandler.SendRequest<TrapResponse>(
                    "TilesAnsTrapsRequest",
                    new Dictionary<string, object>() { { "playerTile", selectedTile } },
                    OnPlayerMoved);

                #region MovePlayerTile - Internal
                // Sets the appropriate variables of the TrapResponse object
                void OnPlayerMoved(TrapResponse response) {
                    m_characterController.transform.position = trapCells[_step].trapPositions[_currentTile].transform.position;
                    _step = response.step;

                    StartCoroutine(ShowResult(response));

                    #region OnPlayerMoved - Internal
                    // Shows the results of the player's move
                    IEnumerator ShowResult(TrapResponse response) {
                        CancelInvoke(nameof(CleanUI));
                        var message = response.coinsObtained > 0
                            ? $"You get {response.coinsObtained}"
                            : $"You lose {response.coinsObtained}";

                        // Display in each result
                        yield return tilesAndTrapsUI.DisplayReward(
                            response.Floor,
                            MinigameName,
                            response.MinigameResult,
                            response.MinigameRewardModels,
                            _customTitleMessage: MessageByResult(response));

                        if (_step >= trapCells.Length) {
                            yield return new WaitForSecondsRealtime(2);
                            FinalizeMinigame(response.MinigameResult);
                        }
                        else 
                            CleanUI();
                    }

                    string MessageByResult(TrapResponse response) =>
                        tilesAndTrapsUI.SetColorByResult(response.MinigameResult switch {
                            MinigameResult.Indeterminated => "Nothing happens",
                            MinigameResult.Win => $"You won {response.coinsObtained} coin{(response.coinsObtained > 1 ? "s" : "")}",
                            MinigameResult.Lose => $"You lose {response.coinsObtained} coin{(response.coinsObtained > 1 ? "s" : "")}",
                            _ => string.Empty,
                        }, response.MinigameResult);

                    #endregion OnPlayerMoved - Internal
                }
                #endregion MovePlayerTile - Internal
            }
            #endregion SetMinigame - Internal
        }

        /// <summary> Get and interpretate the info necesary from the room to play the minigame </summary>
        public override void PlayMinigame() {
            if (!RoomVariables.ContainsKey(AbstractRoom.CHARACTER_CONTROLLER_KEY)) {
                Debug.LogWarning($"<color=red>The {nameof(RoomVariables)} don't contains an entry with the key <b>{AbstractRoom.CHARACTER_CONTROLLER_KEY}</b></color>");
                return;
            }

            m_characterController = (CharacterController)RoomVariables[AbstractRoom.CHARACTER_CONTROLLER_KEY];
            m_characterController.transform.position = startPosition.transform.position;
        }
       

        public override void FinalizeMinigame(MinigameResult _minigameResult) {
            cells.gameObject.SetActive(false);
            base.FinalizeMinigame(_minigameResult);
        }

        /// <summary> Cleans the UI </summary>
        private void CleanUI() => tilesAndTrapsUI.CleanOption(_step);
    }
}