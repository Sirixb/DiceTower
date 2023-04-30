using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public abstract class RoomBase
    {
        public abstract void OnInitialized();
        public abstract void Update();
        public abstract void OnClosed();
    }
}
