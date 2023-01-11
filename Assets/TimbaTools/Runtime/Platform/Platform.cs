using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.Platforms {
    [Flags]
    public enum Platform {
        Steam = 1,
        Playstore = 1 << 1,
        Leia = 1 << 2,
        Voxpop = 1 << 3,
        GRound = 1 << 4
    }
}