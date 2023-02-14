using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.Rooms.TrapRoom
{
    public class TrapRoom : DiceRoomController
    {
        [SerializeField] private TrapUI trapUI;
        private int _step = 0;
        private int _currentTile = 0;
        [SerializeField] private GameObject cells;
        [SerializeField] private GameObject startPosition;
        [SerializeField] private GameObject endPosition;
        [SerializeField] public TrapLevelPosition[] trapCells;

        /// <summary>
        /// Sets the appropriate variables for the TrapRoom
        /// </summary>
        /// <param name="roomData">Data of the room</param>
        /// <param name="playerData">Data of the player</param>
        /// <param name="floor">Number of the floor</param>
        /// <param name="roomIndex">Index of the room</param>
        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            _uiHandler.ShowView("Trap");
            _step = 0;
            cells.SetActive(true);
            _characterController.transform.position = startPosition.transform.position;
            CleanUI();
            trapUI.OnTileSelected -= MovePlayerTile;
            trapUI.OnTileSelected += MovePlayerTile;
        }
        /// <summary>
        /// Moves the player to a selected tile 
        /// </summary>
        /// <param name="selectedTile">Tile number selected by the player</param>
        public void MovePlayerTile(int selectedTile)
        {
            _currentTile = selectedTile;
            var parameters = new Dictionary<string, object>()
            {
                { "playerTile", selectedTile },
                { "stepNumber", _step }
            };
            _requestHandler.SendRequest<TrapResponse>("TrapRequest", parameters, OnPlayerMoved);
        }
        /// <summary>
        /// Sets the appropriate variables of the TrapResponse object
        /// </summary>
        /// <param name="response">TrapResponse object</param>
        private void OnPlayerMoved(TrapResponse response)
        {
            _characterController.transform.position = trapCells[_step].trapPositions[_currentTile].transform.position;
            _step = response.step;
            ShowResult(response);
            if (_step >= 3)
            {
                Invoke(nameof(Victory), 1f);
            }
        }
        /// <summary>
        /// Activates the victory conditions
        /// </summary>
        protected override void Victory()
        {
            cells.gameObject.SetActive(false);
            base.Victory();
        }
        /// <summary>
        /// Shows the results of the player's move
        /// </summary>
        /// <param name="response">TrapResponse object</param>
        private void ShowResult(TrapResponse response)
        {
            CancelInvoke(nameof(CleanUI));
            var message = response.coinsObtained > 0
                ? $"You get {response.coinsObtained}"
                : $"You lose {response.coinsObtained}";

            trapUI.ShowResults(response.Floor, message);
            Invoke(nameof(CleanUI), 2);
        }
        /// <summary>
        /// Cleans the UI
        /// </summary>
        private void CleanUI()
        {
            trapUI.Clean(_step);
        }
        /// <summary>
        /// Accepts the bet
        /// </summary>
        /// <param name="isAccepted">Boolean variable</param>
        protected override void AcceptBet(bool isAccepted)
        {
            throw new System.NotImplementedException();
        }

        [Serializable]
        public class TrapLevelPosition
        {
            public GameObject[] trapPositions;
        }
    }
}