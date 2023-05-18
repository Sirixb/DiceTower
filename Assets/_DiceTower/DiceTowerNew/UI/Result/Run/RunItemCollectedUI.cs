using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RunItemCollectedUI : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private TextMeshProUGUI _countText;

        public void SetItemInfo(Sprite sprite, int mount)
        {
            _image.sprite = sprite;
            _countText.text = mount.ToString();
        }
    }
}
