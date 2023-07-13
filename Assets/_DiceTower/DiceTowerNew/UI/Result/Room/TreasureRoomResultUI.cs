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
        [SerializeField] private GameObject levelGameObject;
        [SerializeField] private GameObject _VFXMaxCoins;

        public Action OnContinue { get; set; }

        

        public void SetIcon(Sprite icon)
        {
          _icon.sprite = icon;
        }
        public void SetLabel(string label)
        {
            if (label.Contains("CO"))
            {
                levelGameObject.SetActive(false);
            }
          _label.text = label;
        }
        public void SetAmount(int amount)
        {
          _amount.text = amount.ToString();
            
            //VFX bag coins
            if (amount >= 10)
            {
              _VFXMaxCoins.SetActive(true);
            }
        }

        public void _OnContinue()
        {
            OnContinue?.Invoke();
        }
    }
}
