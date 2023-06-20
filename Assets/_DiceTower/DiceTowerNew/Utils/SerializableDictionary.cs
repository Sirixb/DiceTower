using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    [Serializable]
    public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
    {
        [SerializeField]
        private List<TKey> keys = new List<TKey>();

        [SerializeField]
        private List<TValue> values = new List<TValue>();

        // save the dictionary to lists
        public void OnBeforeSerialize()
        {
            keys.Clear();
            values.Clear();
            foreach (KeyValuePair<TKey, TValue> pair in this)
            {
                keys.Add(pair.Key);
                values.Add(pair.Value);
            }
        }

        // load dictionary from lists
        public void OnAfterDeserialize()
        {
            this.Clear();

            if (keys.Count != values.Count)
            {
                var diff = values.Count - keys.Count;

                for (int i = 0; i < diff; i++)
                {
                    keys.Add(default);
                }
            }

            for (int i = 0; i < keys.Count; i++)
            {
                var key = keys.ElementAtOrDefault(i);

                if (ContainsKey(key))
                {
                    if(typeof(TKey) == typeof(string))
                    {
                        key = (TKey)(object)string.Empty;
                    }
                    else
                    {
                        key = Activator.CreateInstance<TKey>();
                    }
                }

                this.Add(key, values.ElementAtOrDefault(i));
            }
        }
    }
}
