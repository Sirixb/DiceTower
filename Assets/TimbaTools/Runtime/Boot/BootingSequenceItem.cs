using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Platforms;
using UnityEngine;

namespace Timba.Boot { 

    [Serializable]
    public class BootingSequenceItem {
        public string sceneName;
        public Platform platform;
    }
}