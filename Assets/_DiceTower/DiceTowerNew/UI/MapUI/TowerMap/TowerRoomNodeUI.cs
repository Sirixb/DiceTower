using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using Doozy.Runtime.UIManager.Components;

namespace DiceTowerNew
{
    public enum TowerNodeSize
    {
        Normal, Big
    }

    public class TowerRoomNodeUI : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private UIButton _button;

        public Action OnClick { get; set; }

        private void Awake()
        {
            _button.interactable = false;
        }

        public void SetIcon(Sprite icon, TowerNodeSize size) 
        {
            var rect = transform as RectTransform;

            _image.sprite = icon;

            switch (size)
            {
                case TowerNodeSize.Normal:
                    rect.sizeDelta = new Vector2(160, 160);
                    break;
                case TowerNodeSize.Big:
                    rect.sizeDelta = new Vector2(260, 260);
                    break;
            }
        }

        public void _OnRoomSelected()
        {
            OnClick?.Invoke();
        }

        public void SetUnlockState(bool unlocked)
        {
            _button.interactable = unlocked;
        }
    }
}
