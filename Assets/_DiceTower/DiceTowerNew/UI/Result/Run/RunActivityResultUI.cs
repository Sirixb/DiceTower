using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class RunActivityResultUI : MonoBehaviour
    {
        public Action OnContinue { get; set; }

        public void _OnContinue()
        {
            OnContinue.Invoke();
        }
    }
}
