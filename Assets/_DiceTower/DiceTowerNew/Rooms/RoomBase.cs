using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public interface IRoomBase
    {
        string RoomMusic { get; }
        RoomUIBase UI { get; }
        void OnClosed();
        public void OnInitialized(PlayerRunData runData, IRoomBaseData data, PoolManager poolManager, Canvas canvasRoom, Action<ActivityResult> onRoomActivityFinish);
        void Update();
    }

    public abstract class RoomBase<T, UI> : IRoomBase 
        where T : class, IRoomBaseData 
        where UI : RoomUIBase
    {
        /// <summary>Notifies to the Gameplay Manager, and all the others possible listeners, that the current room activity is finished.</summary>
        protected Action<ActivityResult> OnRoomActivityFinished { get; private set; }

        private PoolManager _poolManager;
        protected Canvas CanvasRoom { get; private set; }
        private UI _roomUI;
        private T _roomData;

        protected PoolManager PoolManager => _poolManager;
        RoomUIBase IRoomBase.UI => _roomUI;

        public string RoomMusic { get; protected set; }

        /// <summary>
        /// </summary>
        public EventsNotifier EventsNotifier{ get; private set; }
        public T RoomData => _roomData;

        public UI RoomUI
        {
            get
            {
                if (_roomUI == null)
                {
                    _roomUI = _poolManager.Spawn<UI>(PoolType.RoomUIPool, Consts.IDs.GetUIObjectID<UI>(), CanvasRoom.transform.position, CanvasRoom.transform);
                }

                return _roomUI;
            }
        }

        public RoomBase(EventsNotifier eventNotifier)
        {
            EventsNotifier = eventNotifier;
        }

        public virtual void Update() { }

        void IRoomBase.OnInitialized(PlayerRunData runData, IRoomBaseData data, PoolManager poolManager, Canvas canvasRoom, Action<ActivityResult> onRoomActivityFinish)
        {
            _roomData = (T)data;
            OnRoomActivityFinished = onRoomActivityFinish;

            CanvasRoom = canvasRoom;
            _poolManager = poolManager;

            RoomUI.OnInitialize();

            if (!string.IsNullOrEmpty(RoomMusic))
            {
                AudioManager.PlayMusic(RoomMusic, true);
            }

            OnInitialized(runData, (T)data);
        }

        protected abstract void OnInitialized(PlayerRunData runData, T data);

        /// <summary>Clean and close room's resources.</summary>
        void IRoomBase.OnClosed()
        {
            OnClosed();

            // TODO: don't destroy, reuse
            GameObject.Destroy(_roomUI.gameObject);
            _roomUI = default;
            // Clear resources.
        }

        protected abstract void OnClosed();
    }
}