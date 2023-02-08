using System.Collections;
using System.Collections.Generic;
using System.IO;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;


namespace _DiceTower.Scripts.DataClasses.DataScriptables
{
    [CreateAssetMenu(fileName = "TowerContainer", menuName = "DiceTowerScriptables/SpriteContainer", order = 1)]
    public class SpriteContainer : SerializedScriptableObject
    {
        [SerializeField] private List<Sprite> spriteList;
        public Dictionary<string, Sprite> SpriteDictionary;

        // Update is called once per frame
        [Sirenix.OdinInspector.Button]
        public void CreateDictionary()
        {
            if (SpriteDictionary != null) return;
            SpriteDictionary = new Dictionary<string, Sprite>();
            for (int i = 0; i < spriteList.Count; i++)
            {
                if (!SpriteDictionary.ContainsKey(spriteList[i].name))
                {
                    SpriteDictionary.Add(spriteList[i].name, spriteList[i]);
                }
            }

            spriteList.Clear();
        }

#if UNITY_EDITOR
        private void CreateSpritesDictionaryAndClearList()
        {
            SpriteDictionary = new Dictionary<string, Sprite>();
            for (int i = 0; i < spriteList.Count; i++)
            {
                if (!SpriteDictionary.ContainsKey(spriteList[i].name))
                {
                    SpriteDictionary.Add(spriteList[i].name, spriteList[i]);
                }
            }

            spriteList.Clear();
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }

#endif
    }
}