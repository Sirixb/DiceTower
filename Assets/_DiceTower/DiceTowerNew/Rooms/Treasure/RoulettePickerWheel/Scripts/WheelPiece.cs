using UnityEngine;
using System;

namespace DiceTowerNew
{
    [Serializable]
    public class WheelPiece
    {
        public string Label { get; set; }
        public Sprite Icon { get; set; }
        public WheelPieceData Data { get; set; }
        public double Weight { get; set; }
        public int Index { get; set; }
    }

}
