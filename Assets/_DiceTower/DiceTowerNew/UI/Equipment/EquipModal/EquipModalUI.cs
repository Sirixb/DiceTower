using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class EquipModalUI : MonoBehaviour
    {
        public Action<bool> OnContinue { get; set; }

        [SerializeField] private EquipInfoUI _currentEquipUI;
        [SerializeField] private EquipInfoUI _newEquipUI;

        public void _OnDiscard()
        {
            OnContinue?.Invoke(false);
        }

        public void _OnEquip()
        {
            OnContinue?.Invoke(true);
        }
    }
}