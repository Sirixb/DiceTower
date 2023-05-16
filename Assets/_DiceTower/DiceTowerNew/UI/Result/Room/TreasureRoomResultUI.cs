using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class TreasureRoomResultUI : MonoBehaviour
    {
      
        
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private TextMeshProUGUI _amount;

        [SerializeField] private Button _onContinueButton;

        public Action OnContinue { get; set; }

        

        public void SetIcon(Sprite icon)
        {
          _icon.sprite = icon;
        }
        public void SetLabel(string label)
        {
          _label.text = label;
        }
        public void SetAmount(int amount)
        {
          _amount.text = amount.ToString();
        }

        public void _OnContinue()
        {
            OnContinue?.Invoke();
        }
    }
}
