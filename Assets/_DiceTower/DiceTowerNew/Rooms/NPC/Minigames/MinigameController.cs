using Doozy.Runtime.UIManager.Containers;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary> Controller abstract class that contains all minigames main data of the minigame to play </summary>
    public abstract class MinigameController : MonoBehaviour
    {
        [SerializeField] protected UIView minigameView;

        protected MinigameData _minigameData;

        public event Action<MinigameResult> OnFinishMinigame;
        public event Action OnOpenView;

        protected ClientMsgSender ClientSender { get; private set; }
        protected GameAssetsManager GameAssetsManager { get; private set; }
        public string MinigameName { get; private set; }
        public Dictionary<string, object> RoomVariables { get; private set; }

        /// <summary> The type of minigame that this controller is </summary>
        public abstract MinigameType MinigameType { get; }

        /// <summary> The key used to open the Node UIView that match </summary>
        protected abstract string MinigameUIView { get; }

        public void Configure(GameAssetsManager gameAssetsManager, ClientMsgSender requestHandler, Action<MinigameResult> onFinishedMinigame, Action onOpenView)
        {
            OnFinishMinigame = onFinishedMinigame;
            OnOpenView = onOpenView;
            GameAssetsManager = gameAssetsManager;
            ClientSender = requestHandler;
        }

        /// <summary> Set the main data of the controller class to use in their sub-classes </summary>
        public virtual void SetMinigame(MinigameData _minigameData)
        {
            MinigameName = _minigameData.MinigameName;
            this._minigameData = _minigameData;
        }

        /// <summary> Set the room specific data required by the minigame </summary>
        public void SetRoomVaribles(Dictionary<string, object> _roomVariables = null) 
        {
            RoomVariables = _roomVariables;
        }

        /// <summary> Open the Doozy Node UI View </summary>
        public virtual void SetActiveView(bool willShow, bool instantHide = false)
        {
            (willShow ? (Action)minigameView.Show : (instantHide ? minigameView.InstantHide : minigameView.Hide))?.Invoke();
            if (willShow)
            { 
                OnOpenView?.Invoke();
            }
        }

        /// <summary> Play the minigame according subclass conditions</summary>
        public abstract void PlayMinigame();

        /// <summary> Finish the minigame invoking each action subscribed into the finish event </summary>
        public virtual void FinalizeMinigame(MinigameResult _minigameResult)
        { 
            OnFinishMinigame?.Invoke(_minigameResult);
        }
    }
}