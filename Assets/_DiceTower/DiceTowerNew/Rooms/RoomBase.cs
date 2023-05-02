using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{

    public interface IRoomBase
    {
        public void OnInitialized(PlayerRunData playerRunData, RoomBaseData data, Action onRoomCompleted, Action onRoomLoss);
    }

    public abstract class RoomBase<T> : RoomBase, IRoomBase where T : RoomBaseData
    {
        public abstract void Update();
        public abstract void OnClosed();

        void IRoomBase.OnInitialized(PlayerRunData playerRunData, RoomBaseData data, Action onRoomCompleted, Action onRoomLoss)
        {
            OnInitialized(playerRunData, data as T, onRoomCompleted, onRoomLoss);
        }

        public abstract void OnInitialized(PlayerRunData playerRunData, T data, Action onRoomCompleted, Action onRoomLoss);
    }

    public abstract class RoomBase 
    {
        
    }

}
