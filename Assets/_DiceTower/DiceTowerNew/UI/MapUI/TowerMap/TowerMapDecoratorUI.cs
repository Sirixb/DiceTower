using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class TowerMapDecoratorUI : MonoBehaviour
    {
        [SerializeField] private Image _decorationImage;
        public void SetSprite(Sprite sprite)
        {
            _decorationImage.sprite = sprite;
        }
    }
}
