using System;
using Doozy.Runtime.UIManager.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class NewEquipmentToolTip : MonoBehaviour
    {
    
        public Action OnSelect { get; set; }
        public Action OnDeselect { get; set; }

        [Header("ToolTip")]
       [Header("ToolTip")]
        public GameObject _toolTip;
        [SerializeField] private TextMeshProUGUI _toolTipNameText;
        [SerializeField] private Image _ToolTipIcon;
        [SerializeField] private TextMeshProUGUI _toolTipLevelText;
        public TextMeshProUGUI[] _toolTipDicesText;
        [SerializeField] private TextMeshProUGUI _toolTipEffectNameText;

        private void Awake()
        {
            HidePopUp();
        }

        public void _OnSelect()
        {
            HidePopUp();
            OnSelect?.Invoke();
        }

        public void _OnDeselect()
        {
            OnDeselect?.Invoke();
            HidePopUp();
        }

        public void ShowPopUp(Sprite iconCurrentEquipment, Equipment playerEquipment)
        {
            gameObject.SetActive(true);
            SetToolTipEquipmentUI(iconCurrentEquipment, playerEquipment);
        }

        private void SetToolTipEquipmentUI(Sprite iconCurrentEquipment, Equipment currentEquipment)
        {
            _ToolTipIcon.sprite = iconCurrentEquipment;
            _toolTipNameText.text = currentEquipment.EquipValue.Name.ToString();
            _toolTipLevelText.text = currentEquipment.Level.ToString();

            for (int i = 0; i < _toolTipDicesText.Length; i++)
            {
                _toolTipDicesText[i].text = currentEquipment.Dices[i].DieValue.ToString();
            }
            _toolTipEffectNameText.text = "Effect: " + currentEquipment.Effect.ToString() + "\n";
        }
    
        public void HidePopUp()
        {
            gameObject.SetActive(false);
        }
    }
}