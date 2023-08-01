using System;
using System.Collections.Generic;
using CBS.UI;
using DiceTower;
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
        [SerializeField] private DiceVisual[] diceVisuals, _newDicesVisuals;
        [SerializeField] List<Sprite> diceBackgrounds = new List<Sprite>();
        [SerializeField] private TextMeshProUGUI _EffectNameText;

		[Space(30)]
		[Header("New Equipment")]
		[SerializeField] private TextMeshProUGUI _newNameTitleText;
		[SerializeField] private TextMeshProUGUI _newNameText;
		[SerializeField] private Image _newIcon;
		[SerializeField] private TextMeshProUGUI _newLevelText;
		[SerializeField] private TextMeshProUGUI _newEffectNameText;

		public Action OnEquip { get; set; }
		public Action OnDiscard { get; set; }

		[Space(30)]
		[Header("ToolTip")]
		public GameObject _toolTip;
		public RectTransform _toolTipArrow;
		[SerializeField] private TextMeshProUGUI _toolTipNameText;
		[SerializeField] private Image _ToolTipIcon;
		[SerializeField] private TextMeshProUGUI _toolTipLevelText;
		public TextMeshProUGUI[] _toolTipDicesText;
		[SerializeField] private TextMeshProUGUI _toolTipEffectNameText;
		[SerializeField] private float arrowOffset = 50f;
        [SerializeField] private Button screenDetectorButton;

        private void Awake()
		{
			_onEquipButton.onClickEvent.AddListener(_OnEquip);
			_onDiscardButton.onClickEvent.AddListener(_OnDiscard);
			HidePopUp();
			screenDetectorButton.onClick.AddListener(HideToolTip);
		}

		public void _OnEquip()
		{
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Upgrade_UpgradeButton);
            HidePopUp();
			OnEquip?.Invoke();
		}

		public void _OnDiscard()
		{
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_DiscardButton);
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
			_NameText.text = currentEquipment.EquipmentType.ToString() + " " + currentEquipment.EquipValue.Name.ToString();
			_LevelText.text = currentEquipment.Level.ToString();

			for (int i = 0; i < diceVisuals.Length; i++)
			{
                diceVisuals[i].SetValue(currentEquipment.Dices[i].DieValue.ToString());
                diceVisuals[i].SetBackground(diceBackgrounds[(int)currentEquipment.Effect]);
                diceVisuals[i].SetTextColor(currentEquipment.Effect);
            }
			_EffectNameText.text = "Effect: " + currentEquipment.Effect.ToString() + "\n";
		}
		private void SetNewEquipmentUI(Sprite icon, EquipmentReward newEquipment)
		{
			_newIcon.sprite = icon;
			_newNameTitleText.text = "New " + newEquipment.Type.ToString();
			_newNameText.text = newEquipment.Type.ToString() + " " + newEquipment.Value.Name.ToString();
			_newLevelText.text = newEquipment.Level.ToString();

			for (int i = 0; i < _newDicesVisuals.Length; i++)
			{
                _newDicesVisuals[i].SetValue(newEquipment.Dices[i].DieValue.ToString());
                _newDicesVisuals[i].SetBackground(diceBackgrounds[(int)newEquipment.Effect]);
                _newDicesVisuals[i].SetTextColor(newEquipment.Effect);
            }
			_newEffectNameText.text = "Effect: " + newEquipment.Effect.ToString() + "\n";
		}

		public void HidePopUp()
		{
			gameObject.SetActive(false);
		}

		public void ShowToolTip(List<Equipment> playerCurrentEquipment, string spriteContainer, GameAssetsManager gameAssetsManager)
		{
			//Tooltip
			for (int i = 0; i < playerCurrentEquipment.Count; i++)
			{
				var equipmentType = playerCurrentEquipment[i].EquipmentType.ToString();
				var equipmentName = playerCurrentEquipment[i].EquipValue.Name.ToString();
				var equipmentLevel = playerCurrentEquipment[i].Level.ToString();
				var equipmentEfect = playerCurrentEquipment[i].Effect.ToString();
				var equipmentDice = playerCurrentEquipment[i].Dices;
				var equipmentIcon = _Icons[i].sprite = gameAssetsManager.LoadSprite(spriteContainer, equipmentType + "_" + equipmentName);

				var arrowPositionX = _equipmentButtons[i].rectTransform.position.x;
				var arrowPosition = new Vector3(arrowPositionX + arrowOffset, _toolTipArrow.position.y, _toolTipArrow.position.z);

				_equipmentButtons[i].onClickEvent.AddListener(() =>
				 {
					 _toolTip.SetActive(true);
					 _toolTipNameText.text = equipmentType + " " + equipmentName;
					 _toolTipLevelText.text = equipmentLevel;
					 _toolTipEffectNameText.text = "Effect: " + equipmentEfect;
					 _ToolTipIcon.sprite = equipmentIcon;
					 for (int o = 0; o < equipmentDice.Length; o++)
					 {
						 _toolTipDicesText[o].text = equipmentDice[o].DieValue.ToString();
					 }
					 _toolTipArrow.position = arrowPosition;
				 });
			}
		}
		public void HideToolTip()
		{
			_toolTip.SetActive(false);
		}
	}
}