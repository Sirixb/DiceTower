using System;
using Doozy.Runtime.UIManager.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class NewEquipmentUI : MonoBehaviour
    {
        [SerializeField] private UIButton _onEquipButton;
        [SerializeField] private UIButton _onDiscardButton;

        [Header("Current Equipment")]
        [SerializeField] private TextMeshProUGUI _NameTitleText;
        [SerializeField] private TextMeshProUGUI _NameText;
        [SerializeField] private Image _Icon;
        public Image[] _Icons = new Image[6];
        public UIButton[] _equipmentButtons = new UIButton[6];
        [SerializeField] private TextMeshProUGUI _LevelText;
        [SerializeField] private TextMeshProUGUI[] _DicesText;
        [SerializeField] private TextMeshProUGUI _EffectNameText;

        [Space(30)]
        [Header("New Equipment")]
        [SerializeField] private TextMeshProUGUI _newNameTitleText;
        [SerializeField] private TextMeshProUGUI _newNameText;
        [SerializeField] private Image _newIcon;
        [SerializeField] private TextMeshProUGUI _newLevelText;
        [SerializeField] private TextMeshProUGUI[] _newDicesText;
        [SerializeField] private TextMeshProUGUI _newEffectNameText;

        public Action OnEquip { get; set; }
        public Action OnDiscard { get; set; }

        [Space(30)]
        [Header("ToolTip")]
        public GameObject _toolTip;
        [SerializeField] private TextMeshProUGUI _toolTipNameText;
        [SerializeField] private Image _ToolTipIcon;
        [SerializeField] private TextMeshProUGUI _toolTipLevelText;
        public TextMeshProUGUI[] _toolTipDicesText;
        [SerializeField] private TextMeshProUGUI _toolTipEffectNameText;

        private void Awake()
        {
            _onEquipButton.onClickEvent.AddListener(_OnEquip);
            _onDiscardButton.onClickEvent.AddListener(_OnDiscard);
            HidePopUp();
        }

        public void _OnEquip()
        {
            HidePopUp();
            OnEquip?.Invoke();
        }

        public void _OnDiscard()
        {
            OnDiscard?.Invoke();
            HidePopUp();
        }

        public void ShowPopUp(Sprite iconNewEquipment, EquipmentReward newEquipment, Sprite iconCurrentEquipment, Equipment playerEquipment/*,  List<Equipment> playerCurrentEquipment */)
        {
            gameObject.SetActive(true);

            SetCurrentEquipmentUI(iconCurrentEquipment, playerEquipment);
            SetNewEquipmentUI(iconNewEquipment, newEquipment);
        }

        private void SetCurrentEquipmentUI(Sprite iconCurrentEquipment, Equipment currentEquipment)
        {
            _Icon.sprite = iconCurrentEquipment;
            _NameTitleText.text = "Equipped " + currentEquipment.EquipmentType.ToString();
            _NameText.text = currentEquipment.EquipmentType.ToString() + " "+currentEquipment.EquipValue.Name.ToString();
            _LevelText.text = currentEquipment.Level.ToString();

            for (int i = 0; i < _DicesText.Length; i++)
            {
                _DicesText[i].text = currentEquipment.Dices[i].DieValue.ToString();
            }
            _EffectNameText.text = "Effect: " + currentEquipment.Effect.ToString() + "\n";
        }
        private void SetNewEquipmentUI(Sprite icon, EquipmentReward newEquipment)
        {
            _newIcon.sprite = icon;
            _newNameTitleText.text = "New " + newEquipment.Type.ToString();
            _newNameText.text = newEquipment.Type.ToString()+ " "+ newEquipment.Value.Name.ToString();
            _newLevelText.text = newEquipment.Level.ToString();

            for (int i = 0; i < _newDicesText.Length; i++)
            {
                _newDicesText[i].text = newEquipment.Dices[i].DieValue.ToString();
            }
            _newEffectNameText.text = "Effect: " + newEquipment.Effect.ToString() + "\n";
        }

        public void HidePopUp()
        {
            gameObject.SetActive(false);
        }
    }
}