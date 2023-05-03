using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{

    public interface IRoomBase
    {
        void OnClosed();
        public void OnInitialized(PlayerRunData playerRunData, RoomBaseData data, Action<RoomActivityResult> onRoomActivityFinish);
    }

    public abstract class RoomBase { }
    public abstract class RoomBase<T> : RoomBase, IRoomBase where T : RoomBaseData
    {
        /// <summary>Notifies to the Gameplay Manager, and all the others possible listeners, that the current room activity is finished.</summary>
        protected Action<RoomActivityResult> OnRoomActivityFinished { get; private set; }

        public virtual void Update() { }

        void IRoomBase.OnInitialized(PlayerRunData playerRunData, RoomBaseData data, Action<RoomActivityResult> onRoomActivityFinish)
        {
            OnRoomActivityFinished = onRoomActivityFinish;

            OnInitialized(playerRunData, data as T);
        }

        protected abstract void OnInitialized(PlayerRunData playerRunData, T data);
        public abstract void OnClosed();
    }
}
