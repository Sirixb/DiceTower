using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class UtilsUI
    {
        public static void SetPositionConfig(RectTransform rect, PositionConfig position)
        {
            rect.anchorMin = position.AnchorMin;
            rect.anchorMax = position.AnchorMax;
            rect.offsetMax = new Vector2(position.Right, position.Top);
            rect.offsetMin = new Vector2(position.Left, position.Bottom);
        }
    }
}
