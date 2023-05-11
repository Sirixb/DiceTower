using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RunActivityResultUI : MonoBehaviour
    {
        public Action OnContinue { get; set; }
        [SerializeField] private ScrollRect _scroll;

        public void _OnContinue()
        {
            OnContinue.Invoke();
        }
    }
}
