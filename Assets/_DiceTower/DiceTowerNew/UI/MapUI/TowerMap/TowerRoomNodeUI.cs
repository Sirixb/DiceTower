using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
	public enum TowerNodeSize
	{
		Normal, Big
	}

	public class TowerRoomNodeUI : MonoBehaviour
	{
		[SerializeField] private Image _image, _glowImage;
		[SerializeField] private Button _button;
		[SerializeField] private Image _background_Off;
		[SerializeField] private Image _background_QuestionMark;
		[SerializeField] private RectTransform _roomSelectedContainer;

		public Action OnClick { get; set; }
		private bool _selected = false;

		Color originalColor;

		private void Awake()
		{
			_button.interactable = false;
			originalColor = _glowImage.color;
		}

		public void SetIcon(Sprite icon, TowerNodeSize size, bool hasQuestionMark) 
		{
			var rect = transform as RectTransform;

			_image.sprite = icon;
			_image.gameObject.SetActive(!hasQuestionMark);
			_background_QuestionMark.gameObject.SetActive(hasQuestionMark);

			switch (size)
			{
				case TowerNodeSize.Normal:
					rect.sizeDelta = new Vector2(200, 200);
					break;
				case TowerNodeSize.Big:
					rect.sizeDelta = new Vector2(300, 300);
					break;
			} 
		}

		public void Show(bool isSelected)
		{
			_roomSelectedContainer.gameObject.SetActive(isSelected);
		}

		public void _OnRoomSelected()
		{
			_selected = true;
			OnClick?.Invoke();
			_image.gameObject.SetActive(true);
			_background_QuestionMark.gameObject.SetActive(false);

			_roomSelectedContainer.gameObject.SetActive(true);
		}

		public void SetIconOpacity(float opacity)
        {
			_image.color = new Color(1,1,1,opacity);
        }

		public void SetGlowOpacity(float opacity)
        {
			_glowImage.color = new Color(originalColor.r,originalColor.g,originalColor.b,opacity);
        }

		public void SetUnlockState(bool unlocked, bool isOld)
		{
			_button.interactable = unlocked;

			if (!_selected)
			{
				_background_Off.gameObject.SetActive(!unlocked && !isOld);
			}
		}

        public void QuestionMarkOff(bool QuestionMark)
        {
			if (_image.sprite.name == "Icon_Batle" || _image.sprite.name == "Icon_Boss")
				return;

			_image.gameObject.SetActive(QuestionMark);
            _background_QuestionMark.gameObject.SetActive(!QuestionMark);
        }
    }
}
