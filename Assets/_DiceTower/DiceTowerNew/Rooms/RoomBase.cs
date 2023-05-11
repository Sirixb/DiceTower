using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public interface IRoomBase
    {
        RoomUIBase UI { get; }
        void OnClosed();
        public void OnInitialized(Player player, IRoomBaseData data, PoolManager poolManager, Canvas canvasRoom, Action<ActivityResultInfo> onRoomActivityFinish);
        void Update();
    }

    public abstract class RoomBase<T, UI> : IRoomBase where T : IRoomBaseData where UI : RoomUIBase
    {
        /// <summary>Notifies to the Gameplay Manager, and all the others possible listeners, that the current room activity is finished.</summary>
        protected Action<ActivityResultInfo> OnRoomActivityFinished { get; private set; }

        private PoolManager _poolManager;
        private Canvas _canvasRoom;
        private UI _roomUI;
        private T _data;
        private Player _player;

        protected PoolManager PoolManager => _poolManager;
        RoomUIBase IRoomBase.UI => _roomUI;
        protected T RoomData => _data;
        protected Player Player => _player;

        public UI RoomUI 
        {
            get 
            {
                if(_roomUI == null)
                {
                    _roomUI = _poolManager.Spawn<UI>(PoolType.RoomUIPool, Consts.IDs.GetUIObjectID<UI>(), default, _canvasRoom.transform);
                }

                return _roomUI;
            }
        }


        public virtual void Update() { }

        void IRoomBase.OnInitialized(Player player, IRoomBaseData data, PoolManager poolManager, Canvas canvasRoom, Action<ActivityResultInfo> onRoomActivityFinish)
        {
            OnRoomActivityFinished = onRoomActivityFinish;

            _canvasRoom = canvasRoom;
            _poolManager = poolManager;
            _data = (T)data;
            _player = player;

            RoomUI.OnInitialize();


            OnInitialized(player.RunData, _data);
        }

        protected abstract void OnInitialized(PlayerRunData playerRunData, T data);
        
        /// <summary>Clean and close room's resources.</summary>
        void IRoomBase.OnClosed()
        {
            // TODO: don't destroy, reuse
            GameObject.Destroy(_roomUI.gameObject);
            _roomUI = default;

            // Clear resources.
            OnClosed();
        }

        protected abstract void OnClosed();
    }
}
