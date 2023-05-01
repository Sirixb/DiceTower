using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class DieUI : PoolManagedBehavior
    {
        [SerializeField] private TextMeshProUGUI _text;
        public Action OnDieCliked;

        public void SetNumber(int value)
        {
            _text.text = value.ToString();
        }

        // Called from the editor
        public void _OnDieClicked()
        {
            Debug.Log("Die click");
            OnDieCliked?.Invoke();
        }
    }
}
