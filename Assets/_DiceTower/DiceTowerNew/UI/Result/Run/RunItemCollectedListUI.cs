using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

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
        [SerializeField] private ContentSizeFitter _fitter;

        private RunEquipmentCollectedUI[] _itemsObj;

        public IEnumerator SetItems(params RewardUIInfo[] items)
        {
            yield return 0;

            Clear();

            _itemsObj = new RunEquipmentCollectedUI[items.Length];

            for (int i = 0; i < items.Length; i++)
            {
                var item = Instantiate(_itemPrefab, _innerParent);

                item.SetItemInfo(items[i]);

                _itemsObj[i] = item;
            }

            StartCoroutine(EnableFitter());
        }

        private IEnumerator EnableFitter()
        {
            _fitter.enabled = false;

            yield return null;

            _fitter.enabled = true;
        }

        public void Clear()
        {
            if (_itemsObj != null)
            {
                for (int i = 0; i < _itemsObj.Length; i++)
                {
                    Destroy(_itemsObj[i].gameObject);
                }
                _itemsObj = null;
            }
        }
    }
}
