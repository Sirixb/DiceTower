using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class DieUI : PoolManagedObject
    {
        [SerializeField] private TextMeshProUGUI _text;
        public Action OnDieCliked;

        public void SetNumber(int value)
        {
            _text.text = value.ToString();
        }

        public void _OnDieClicked()
        {
            Debug.Log("Die click");
            OnDieCliked?.Invoke();
        }
    }
}
