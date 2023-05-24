using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class EquipInfoUI : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI[] _dicesText;
        [SerializeField] private TextMeshProUGUI _equipNameText;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private TextMeshProUGUI _equipEffectDescriptionText;
        [SerializeField] private TextMeshProUGUI _equipmentTypeText;

        public void SetDiceText(int[] dices)
        {
            for (int i = 0; i < dices.Length; i++)
            {
                _dicesText[i].text = dices[i].ToString();
            }
        }

        public void SetLevelText(int level)
        {
            _levelText.text = level.ToString();
        }

        public void SetName(string name)
        {
            _equipNameText.text = name;
        }

        public void SetEquipmentType(string type)
        {
            _equipmentTypeText.text = type;
        }

        public void SetDescription(string description)
        {
            _equipEffectDescriptionText.text = name;
        }
    }
}