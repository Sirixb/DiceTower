using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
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

        protected override void Victory()
        {
            cells.gameObject.SetActive(false);
            base.Victory();
        }

        private void ShowResult(TrapResponse response)
        {
            CancelInvoke(nameof(CleanUI));
            var message = response.coinsObtained > 0
                ? $"You get {response.coinsObtained}"
                : $"You lose {response.coinsObtained}";

            trapUI.ShowResults(response.Floor, message);
            Invoke(nameof(CleanUI), 2);
        }

        private void CleanUI()
        {
            trapUI.Clean(_step);
        }

        protected override void AcceptBet(bool isAccepted)
        {
            throw new System.NotImplementedException();
        }

        public override void Calculate(List<int> ints)
        {
            throw new System.NotImplementedException();
        }

        public override int GetEnemiesAmount()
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