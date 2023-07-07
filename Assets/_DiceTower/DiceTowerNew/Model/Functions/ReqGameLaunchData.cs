using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public partial class ServerFunctions
    {
        public S2C_ReqGameLaunchData SendReqGameLaunchData()
        {
            var msg = new S2C_ReqGameLaunchData();

            msg.Success = ErrorCode.Success;

            msg.IsFTUE = _db.GetIsFTUE();

            if (msg.IsFTUE)
            {
                msg.FTUEData = _db.GetFTUEData();
            }

            return msg;
        }
    }
}
