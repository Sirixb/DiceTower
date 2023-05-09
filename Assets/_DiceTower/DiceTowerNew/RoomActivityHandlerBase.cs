using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public abstract class RoomActivityResultHandlerBase 
    {
        public abstract void OnActivityFinish(RoomResultInfo result);
    }

    public class CombatRoomActivityHandler : RoomActivityResultHandlerBase
    {
        public override void OnActivityFinish(RoomResultInfo result)
        {

        }
    }
}
