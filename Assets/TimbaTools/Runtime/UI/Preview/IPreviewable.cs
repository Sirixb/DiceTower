using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.UI {
    public interface IPreviewable {
        string DisplayName { get; }
        Sprite Sprite { get; }
        Sprite[] Sprites { get; }
    }
}