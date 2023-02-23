using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.Networking;
using Timba.Patterns;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;

namespace _DiceTower.Scripts.GameplayScripts.Minigames {
    /// <summary> Controller abstract class that contains all minigames main data of the minigame to play </summary>
    public abstract class MinigameController : MonoBehaviour {
        public string MinigameName { get; protected set; }
        public Dictionary<string, object> RoomVariables { get; protected set; }

        protected MinigameData m_minigameData;
        protected IRequestHandler m_requestHandler;

        public event Action<MinigameResult> OnFinishMinigame;
        public event Action OnOpenView;

        public UIHandler UIHandler { get; protected set; }

        /// <summary> The type of minigame that this controller is </summary>
        public abstract MinigameType MinigameType { get; }

        /// <summary> The key used to open the Node UIView that match </summary>
        protected abstract string MinigameUIView { get; }

        private void Awake() {
            UIHandler = ServiceLocator.Instance.GetService<UIHandler>();
            m_requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
        }

        protected void OnEnable() {
            OnFinishMinigame = null;
            OnOpenView = null;
        }

        /// <summary> Set the main data of the controller class to use in their sub-classes </summary>
        public virtual void SetMinigame(MinigameData _minigameData) {
            MinigameName = _minigameData.minigameName;
            m_minigameData = _minigameData;
        }
        
        /// <summary> Set the room specific data required by the minigame </summary>
        public void SetRoomVaribles(Dictionary<string, object> _roomVariables = null) => RoomVariables = _roomVariables;

        /// <summary> Open the Doozy Node UI View </summary>
        public virtual void OpenView() { 
            UIHandler.ShowView(MinigameUIView);
            OnOpenView?.Invoke();
        }

        /// <summary> Play the minigame according subclass conditions</summary>
        public abstract void PlayMinigame();

        /// <summary> Finish the minigame invoking each action subscribed into the finish event </summary>
        public virtual void FinalizeMinigame(MinigameResult _minigameResult) => OnFinishMinigame?.Invoke(_minigameResult);
    }
}