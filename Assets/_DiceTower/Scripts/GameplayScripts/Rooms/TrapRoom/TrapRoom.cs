using DiceTower;
using DiceTower.Minigames;
using System.Collections.Generic;
using UnityEngine;
using static DiceTower.MinigameDatabase;
using static DiceTower.Minigames.TilesAnsTrapsUI;

namespace DiceTower {
    public class TrapRoom : AbstractRoom, IMinigame {
        [SerializeField] private GameObject cells;
        [SerializeField] private GameObject startPosition;
        [SerializeField] private GameObject endPosition;
        [SerializeField] public TrapLevelPosition[] trapCells;

        public MinigameData MinigameData => _roomData.MinigameData;
        public MinigameController MinigameController { get; set; }
        public IMinigame IMinigame { get; set; }

        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex) {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            _uiHandler.ShowView("Trap");
        }

        public override void PlayRoom() => 
            IMinigame.StartMinigame(new Dictionary<string, object>() { [CHARACTER_CONTROLLER_KEY] = _characterController });


        /// <summary> [IMinigame Function] Function invoked when the minigame Starts </summary>
        public void OnStartMinigame() => SetBet();

        /// <summary> [IMinigame Function] Function invoked when the minigame ends </summary>
        public void GoToNextRoom() => CompleteRoom();

        /// <summary> Accepts the bet </summary>
        /// <param name="isAccepted">Boolean variable</param>
        protected override void AcceptBet(bool isAccepted) { }
    }
}