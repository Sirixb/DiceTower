using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace _DiceTower.Scripts.DataClasses.DataScriptables
{
    [CreateAssetMenu(fileName = "TowerMap", menuName = "DiceTowerScriptables/TowerMap", order = 1)]
    public class TowerMapScriptable : ScriptableObject
    {
        public TowerMap towerMap;

#if UNITY_EDITOR
        /// <summary>
        /// Generates a json file by writing all the data in the TowerMapScriptable.
        /// </summary>
        [Sirenix.OdinInspector.Button]
        public void GenerateJson()
        {
            towerMap.id = name;
            string json = JsonUtility.ToJson(towerMap, true);


            string path = $"{Application.dataPath}/_DiceTower/Jsons/{name}.txt";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.WriteAllText(path, json);
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        
#endif
    }
}