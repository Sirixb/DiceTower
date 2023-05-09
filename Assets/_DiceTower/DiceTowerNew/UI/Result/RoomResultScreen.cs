using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class RoomResultUIControlBase : MonoBehaviour
    {
        public abstract void ShowResult(RoomResultInfo activityResult, Action onContinue);

    }
}
