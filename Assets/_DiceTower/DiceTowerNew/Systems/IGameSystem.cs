using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class GameSystemBase : MonoBehaviour
    {
        public abstract void OnInit(ClientMsgSender clientSender);
        public abstract void OnExit();
    }
}
