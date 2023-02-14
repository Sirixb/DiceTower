using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.Networking;
using System;
using Timba.Patterns;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;

namespace _DiceTower.Scripts.GameplayScripts {
    /// <summary> Controller abstract class that contains all minigames main data of the minigame to play </summary>
    public abstract class MinigameController : MonoBehaviour {
        public string MinigameName { get; protected set; }
        protected MinigameData m_minigameData;
        protected AssetsManager m_assetManager;
        protected UIHandler m_uiHandler;
        protected IRequestHandler m_requestHandler;

        public event Action<MinigameResult> OnFinishMinigame;
        public event Action OnOpenView;

        /// <summary> The type of minigame that this controller is </summary>
        public abstract MinigameType MinigameType { get; }

        /// <summary> The key used to open the Node UIView that match </summary>
        protected abstract string MinigameUIView { get; }

        private void Awake() {
            m_assetManager = ServiceLocator.Instance.GetService<AssetsManager>();
            m_uiHandler = ServiceLocator.Instance.GetService<UIHandler>();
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

        /// <summary> Open the Doozy Node UI View </summary>
        public virtual void OpenView() { 
            m_uiHandler.ShowView(MinigameUIView);
            OnOpenView?.Invoke();
        }

        /// <summary> Play the minigame according subclass conditions</summary>
        public abstract void PlayMinigame();

        /// <summary> Finish the minigame invoking each action subscribed into the finish event </summary>
        public void FinalizeMinigame(MinigameResult _minigameResult) => OnFinishMinigame?.Invoke(_minigameResult);
    }
}