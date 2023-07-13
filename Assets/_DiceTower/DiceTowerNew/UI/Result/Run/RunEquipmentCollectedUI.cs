using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RunEquipmentCollectedUI : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _levelText;

        public void SetItemInfo(RewardUIInfo data)
        {
            if (data.Info is CurrencyReward)
            {
                var equipCurrency = data.Info as CurrencyReward;
                _image.sprite = data.Sprite;
                _nameText.text = equipCurrency.Name;
                _levelText.gameObject.SetActive(false);
            }
            else
            { 
                var equip = data.Info as EquipmentReward;
                _image.sprite = data.Sprite;
                _nameText.text = equip.Name;
                _levelText.gameObject.SetActive(true);
                _levelText.text = equip.Level.ToString();
            }
        }
    }
}
