using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;

namespace _DiceTower.Scripts.GameplayScripts {
    /// <summary> Class used by the RoomController. </summary>
    public interface IMinigame {
        /// <summary> CONFIGURE IN ROOM CONTROLLER: Data of the minigame used by the controller to set the necessaries to play </summary>
        MinigameData MinigameData { get; }

        /// <summary> Controller used to play the minigame according controller rules and parameters </summary>
        MinigameController MinigameController { get; set; }

        public void SetController(MinigameController _minigameController) {
            MinigameController = _minigameController;

            if (MinigameData != null)
                MinigameController.SetMinigame(MinigameData);
            else
                Debug.LogWarning($"<color=red>Couldn't set minigame to controller because the minigameData is null</color>");

            if (MinigameController != null) MinigameController.OnFinishMinigame += FinishMinigame;
        }

        /// <summary> Funcion used to start the minigame </summary>
        void StartMinigame();

        /// <summary> Finish the minigame and invoke a function according the result </summary>
        void FinishMinigame(MinigameResult _minigameResult) {
            if (MinigameController != null) MinigameController.OnFinishMinigame -= FinishMinigame;
            GoToNextRoom();
        }

        void GoToNextRoom();
    }
}