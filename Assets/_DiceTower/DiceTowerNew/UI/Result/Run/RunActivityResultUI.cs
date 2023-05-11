using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RunActivityResultUI : MonoBehaviour
    {
        [SerializeField] private ScrollRect _scroll;
        [SerializeField] TextMeshProUGUI _totalCoinsCountText;
        [SerializeField] TextMeshProUGUI _enemiesBeatenCountText;

        public Action OnContinue { get; set; }

        public void _OnContinue()
        {
            OnContinue.Invoke();
        }
    }
}
