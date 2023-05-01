using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{

    public interface IRoomBase
    {
        public void OnInitialized(RoomBaseData data);
    }

    public abstract class RoomBase<T> : RoomBase, IRoomBase where T : RoomBaseData
    {
        public abstract void Update();
        public abstract void OnClosed();

        void IRoomBase.OnInitialized(RoomBaseData data)
        {
            OnInitialized(data as T);
        }

        public abstract void OnInitialized(T data);
    }

    public abstract class RoomBase {  }

}
