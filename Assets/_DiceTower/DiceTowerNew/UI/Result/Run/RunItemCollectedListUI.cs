using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class RewardUIInfo 
    {
        public Sprite Sprite { get; set; }
        public RewardInfo Info { get; set; }
    }


    public class RunItemCollectedListUI : MonoBehaviour
    {
        [SerializeField] private RectTransform _innerParent;
        [SerializeField] private RunEquipmentCollectedUI _itemPrefab;

        private RunEquipmentCollectedUI[] _itemsObj;
        public void SetItems(params RewardUIInfo[] items)
        {
            if(_itemsObj != null)
            {
                for (int i = 0; i < _itemsObj.Length; i++)
                {
                    Destroy(_itemsObj[i].gameObject);
                }
                _itemsObj = null;
            }
            
            _itemsObj = new RunEquipmentCollectedUI[items.Length];

            for (int i = 0; i < items.Length; i++)
            {
                var item = Instantiate(_itemPrefab, _innerParent);

                item.SetItemInfo(items[i]);

                _itemsObj[i] = item;
            }
        }
    }
}
