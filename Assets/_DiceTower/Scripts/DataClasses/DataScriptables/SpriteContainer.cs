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

        /// <summary>
        /// Create a dictionary of the sprites from the list.
        /// </summary>
        /// <param name="spriteList">The list of sprites.</param>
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
        
        /// <summary>
        /// Create a dictionary of the sprites from the list and clear the list.
        /// </summary>
        /// <param name="spriteList">The list of sprites.</param>
        [Sirenix.OdinInspector.Button]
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