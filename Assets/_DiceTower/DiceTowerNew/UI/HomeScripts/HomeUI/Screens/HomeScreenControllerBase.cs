using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class HomeScreenControllerBase : MonoBehaviour
    {
        public abstract void OnInit(ClientMsgSender sender, GameAssetsManager assetsManager);
        public abstract void OnScreenEnter();
        public abstract void OnScreenExit();
    }
}