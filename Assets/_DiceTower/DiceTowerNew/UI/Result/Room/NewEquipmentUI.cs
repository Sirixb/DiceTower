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
		[SerializeField] private TextMeshProUGUI _newNameText;
		[SerializeField] private Image _newIcon;
		[SerializeField] private TextMeshProUGUI _newLevelText;
		[SerializeField] private TextMeshProUGUI[] _newDicesText;
		[SerializeField] private TextMeshProUGUI _newEffectNameText;

		public Action OnEquip { get; set; }
		public Action OnDiscard { get; set; }
 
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

		public void ShowPopUp(EquipmentReward newEquipment)
		{
			gameObject.SetActive(true);
			
			SetNewEquipmentUI(newEquipment);
		}

		private void SetNewEquipmentUI(EquipmentReward newEquipment)
		{
			//  _newIcon;
			_newNameText.text = newEquipment.Value.Name.ToString();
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