using Doozy.Runtime.UIManager.Components;
using Doozy.Runtime.UIManager.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class HomeToggle : MonoBehaviour
    {
        [SerializeField] private UIToggleGroup _toggleGroup;


        private void Awake()
        {
            _toggleGroup.onToggleValueChangedCallback += (ToggleValueChangedEvent x) =>
            {

                Debug.Log(_toggleGroup.firstToggleOnIndex);
            };
        }
    }
}
