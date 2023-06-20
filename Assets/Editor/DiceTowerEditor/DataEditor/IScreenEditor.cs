using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerEditor
{
    public interface IScreenEditor
    {
        string Name { get; }
        void OnEnable();
        void OnGUI(Rect rect);
    }
}
