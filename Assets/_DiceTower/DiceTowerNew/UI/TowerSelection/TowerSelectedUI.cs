using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class TowerSelectedUI : MonoBehaviour
    {
        // TODO: remove this, load the images from the assetDatabase
        [SerializeField] private Sprite[] _towerImages;
        [SerializeField] private Image _towerBackgoundImage;
        public Action<int> OnPlayTower { get; set; }

        private int _index;
        public void SetTower(int index)
        {
            _index = index;
            _towerBackgoundImage.sprite = _towerImages.ElementAtOrDefault(index);
        }

        public void _OnPlayTower()
        {
            OnPlayTower?.Invoke(_index);
        }
    }
}
