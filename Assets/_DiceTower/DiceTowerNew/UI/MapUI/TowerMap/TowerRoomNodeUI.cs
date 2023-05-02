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
        [SerializeField] private Image _image;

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

        public void SetRowParent(Transform parent)
        {
            transform.parent = parent;
            
            var rect = transform as RectTransform;
            rect.transform.localScale = Vector2.one;


        }

    }
}
