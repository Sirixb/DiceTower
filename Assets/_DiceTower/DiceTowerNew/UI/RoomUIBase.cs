using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class RoomUIBase : PoolManagedBehavior
    {
        public abstract RoomResultUIControlBase ResultControl { get; }
        public abstract void OnInitialize();
    }
}
