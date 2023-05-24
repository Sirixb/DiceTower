using System;
using System.Collections.Generic;
using UnityEngine;
using static DiceTower.MinigameDatabase;

namespace DiceTower.Minigames
{
    /// <summary> Controller abstract class that contains all minigames main data of the minigame to play </summary>
    public abstract class MinigameController : MonoBehaviour
    {
        public string MinigameName { get; protected set; }
        public Dictionary<string, object> RoomVariables { get; protected set; }

        protected MinigameData m_minigameData;
        protected IRequestHandler _requestHandler;

        public event Action<MinigameResult> OnFinishMinigame;
        public event Action OnOpenView;

        public UIHandler UIHandler { get; protected set; }

        /// <summary> The type of minigame that this controller is </summary>
        public abstract MinigameType MinigameType { get; }

        /// <summary> The key used to open the Node UIView that match </summary>
        protected abstract string MinigameUIView { get; }

        private void Awake()
        {
            //UIHandler = ServiceLocator.Instance.GetService<UIHandler>();
            //_requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
        }

        public void InitDependencies(UIHandler uiHandler, IRequestHandler requestHandler)
        {
            UIHandler = uiHandler;
            _requestHandler = requestHandler;
        }

        protected void OnEnable()
        {
            OnFinishMinigame = null;
            OnOpenView = null;
        }

        /// <summary> Set the main data of the controller class to use in their sub-classes </summary>
        public virtual void SetMinigame(MinigameData _minigameData)
        {
            MinigameName = _minigameData.minigameName;
            m_minigameData = _minigameData;
        }

        /// <summary> Set the room specific data required by the minigame </summary>
        public void SetRoomVaribles(Dictionary<string, object> _roomVariables = null) => RoomVariables = _roomVariables;

        /// <summary> Open the Doozy Node UI View </summary>
        public virtual void OpenView()
        {
            UIHandler.ShowView(MinigameUIView);
            OnOpenView?.Invoke();
        }

        /// <summary> Play the minigame according subclass conditions</summary>
        public abstract void PlayMinigame();

        /// <summary> Finish the minigame invoking each action subscribed into the finish event </summary>
        public virtual void FinalizeMinigame(MinigameResult _minigameResult) => OnFinishMinigame?.Invoke(_minigameResult);
    }
}