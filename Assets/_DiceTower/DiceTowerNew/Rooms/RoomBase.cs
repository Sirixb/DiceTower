using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{

    public interface IRoomBase
    {
        public void OnInitialized(PlayerRunData playerRunData, RoomBaseData data, Action<RoomActivityResult> onRoomActivityFinish);
    }

    public abstract class RoomBase { }
    public abstract class RoomBase<T> : RoomBase, IRoomBase where T : RoomBaseData
    {
        protected Action<RoomActivityResult> OnRoomActivityFinish { get; private set; }

        public abstract void Update();
        public abstract void OnClosed();

        void IRoomBase.OnInitialized(PlayerRunData playerRunData, RoomBaseData data, Action<RoomActivityResult> onRoomActivityFinish)
        {
            OnRoomActivityFinish = onRoomActivityFinish;

            OnInitialized(playerRunData, data as T);
        }

        protected abstract void OnInitialized(PlayerRunData playerRunData, T data);
    }
}
