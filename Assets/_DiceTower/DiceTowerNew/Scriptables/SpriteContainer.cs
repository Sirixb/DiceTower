using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    [CreateAssetMenu]
    public class SpriteContainer : ScriptableObject
    {
        [SerializeField] private Dictionary<string, Sprite> _icons;
        [SerializeField] private Sprite _defaultSprite;

        [Serializable]
        private struct SpriteInfo
        {
            public string Name;
            public Sprite Sprite;
        }

        [SerializeField] private List<SpriteInfo> _iconList;

        public Sprite GetSprite(string icon)
        {
            if (_icons == null)
            {
                _icons = new Dictionary<string, Sprite>();

                for (int i = 0; i < _iconList.Count; i++)
                {
                    var iconItem = _iconList[i];

                    _icons.Add(iconItem.Name, iconItem.Sprite);
                }
            }

            if(_icons.TryGetValue(icon, out var iconIt))
            {
                return iconIt;
            }
            else
            {
                Debug.LogError($"Icon '{icon}' not found! scriptable: {name}");
            }

            return _defaultSprite;
        }

    }
}
