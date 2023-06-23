using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    [Serializable]
    public class StringBySpriteDictionary : SerializableDictionary<string, Sprite> { }

    [CreateAssetMenu]
    public class SpriteContainer : ScriptableObject
    {
        [SerializeField] protected StringBySpriteDictionary _sprites;

        public SpriteContainer() : base()
        {
            _sprites = new StringBySpriteDictionary();
        }

        public Sprite GetSprite(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                if (_sprites.TryGetValue(id, out var iconIt))
                {
                    return iconIt;
                }
                else if (Application.isPlaying)
                {
                    Debug.LogError($"Icon '{id}' not found! scriptable: {name}");
                }
            }

            return null;
        }

        public void SetSprite(string id, Sprite sprite)
        {
            if (_sprites.TryGetValue(id, out var iconIt))
            {
                _sprites[id] = sprite;
            }
            else
            {
                _sprites.Add(id, sprite);
            }
        }
    }
}
