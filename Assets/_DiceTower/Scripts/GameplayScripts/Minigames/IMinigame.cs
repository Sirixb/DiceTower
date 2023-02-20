using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using System.Collections.Generic;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;

namespace _DiceTower.Scripts.GameplayScripts {
    /// <summary> Class used by the RoomController. </summary>
    public interface IMinigame {
        /// <summary> CONFIGURE IN ROOM CONTROLLER: Data of the minigame used by the controller to set the necessaries to play </summary>
        MinigameData MinigameData { get; }

        /// <summary> Controller used to play the minigame according controller rules and parameters </summary>
        MinigameController MinigameController { get; set; }

        /// <summary> Self reference to acced since inherited classes </summary>
        IMinigame IMinigame { get; set; }

        public sealed void SetController(MinigameController _minigameController) {
            MinigameController = _minigameController;
            IMinigame = this;

            if (MinigameData != null)
                MinigameController.SetMinigame(MinigameData);
            else
                Debug.LogWarning($"<color=red>Couldn't set minigame to controller because the minigameData is null</color>");

            if (MinigameController != null) MinigameController.OnFinishMinigame += FinishMinigame;
        }

        /// <summary> Funtion used to start the minigame </summary>
        public sealed void StartMinigame(Dictionary<string, object> _roomVariables = null) {
            MinigameController?.SetRoomVaribles(_roomVariables);
            MinigameController?.OpenView();
            MinigameController?.PlayMinigame();

            OnStartMinigame();
        }

        /// <summary> Finish the minigame and invoke a function according the result </summary>
        public sealed void FinishMinigame(MinigameResult _minigameResult) {
            if (MinigameController != null) MinigameController.OnFinishMinigame -= FinishMinigame;
            GoToNextRoom();
        }

        /// <summary>
        /// Abstract action invoked when the minigame is played. This will being used by the inherited class
        /// </summary>
        void OnStartMinigame();

        /// <summary>
        /// Abstract action invoked when the minigame is ended. This will being used by the inherited class
        /// </summary>
        void GoToNextRoom();
    }
}