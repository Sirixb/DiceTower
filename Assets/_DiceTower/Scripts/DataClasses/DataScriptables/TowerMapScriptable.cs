using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DiceTower
{
    [CreateAssetMenu(fileName = "TowerMap", menuName = "DiceTowerScriptables/TowerMap", order = 1)]
    public class TowerMapScriptable : ScriptableObject
    {
        public TowerMap towerMap;

#if UNITY_EDITOR
        /// <summary>
        /// Generates a json file by writing all the data in the TowerMapScriptable.
        /// </summary>
        // editor button
        public void _GenerateJson()
        {
            towerMap.id = name;
            string json = JsonUtility.ToJson(towerMap, true);


            string path = $"{Application.dataPath}/_DiceTower/Jsons/{name}.txt";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.WriteAllText(path, json);
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();
        }
        
#endif
    }

#if UNITY_EDITOR

    [CustomEditor(typeof(TowerMapScriptable))]
    public class TowerMapScriptableEditor : Editor
    {
        private TowerMapScriptable _target;
        private void OnEnable()
        {
            _target = (target as TowerMapScriptable);
        }


        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button(nameof(_target._GenerateJson)))
            {
                _target._GenerateJson();
            }
        }
    }
#endif

}