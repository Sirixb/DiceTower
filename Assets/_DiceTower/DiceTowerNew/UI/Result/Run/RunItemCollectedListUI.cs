using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class ItemInfo
    {
        public Sprite Sprite { get; set; }
        public int Amount { get; set; }
    }

    public class RunItemCollectedListUI : MonoBehaviour
    {
        [SerializeField] private RectTransform _innerParent;
        [SerializeField] private RunItemCollectedUI _itemPrefab;

        private RunItemCollectedUI[] _itemsObj;
        public void SetItems(params ItemInfo[] items)
        {
            if(_itemsObj != null)
            {
                for (int i = 0; i < _itemsObj.Length; i++)
                {
                    Destroy(_itemsObj[i].gameObject);
                }
                _itemsObj = null;
            }
            
            _itemsObj = new RunItemCollectedUI[items.Length];

            for (int i = 0; i < items.Length; i++)
            {
                var item = Instantiate(_itemPrefab, _innerParent);

                item.SetItemInfo(items[i].Sprite, items[i].Amount);

                _itemsObj[i] = item;
            }
        }
    }
}
