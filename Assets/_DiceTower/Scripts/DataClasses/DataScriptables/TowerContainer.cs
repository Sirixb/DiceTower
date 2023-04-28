using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Serialization;


namespace DiceTower
{
    [CreateAssetMenu(fileName = "TowerContainer", menuName = "DiceTowerScriptables/TowerContainer", order = 1)]
    public class TowerContainer : ScriptableObject
    {
        public List<TowerMapScriptable> mainRoadTowers;
        public List<TowerMapScriptable> eventTowers;

#if UNITY_EDITOR
        /// <summary>
        /// Generates JSON files with data
        /// </summary>
        /// <param name="mainRoadTowers">list of TowerMapScriptables for the main road</param>
        /// <param name="eventTowers">list of TowerMapScriptables for the events</param>
        /// <returns>JSON file with data</returns>
        
        public void _GenerateTowersDataJson()
        {
            TowersData towersData = new TowersData();
            for (int i = 0; i < mainRoadTowers.Count; i++)
            {
                if (!string.IsNullOrEmpty(mainRoadTowers[i].towerMap.id))
                {
                    towersData.MainRoadTowers.Add(new TowerData(mainRoadTowers[i].towerMap.id));
                }
            }

            for (int i = 0; i < eventTowers.Count; i++)
            {
                if (!string.IsNullOrEmpty(eventTowers[i].towerMap.id))
                {
                    towersData.EventTowers.Add(new TowerData(eventTowers[i].towerMap.id));
                }
            }

            string json = JsonUtility.ToJson(towersData);


            string path = $"{Application.dataPath}/_DiceTower/Jsons/TowersData.txt";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.WriteAllText(path, json);

            UnityEditor.AssetDatabase.Refresh();
        }
#endif
    }
#if UNITY_EDITOR
    [UnityEditor.CustomEditor(typeof(TowerContainer))]
    public class TowerEditor : UnityEditor.Editor
    {
        private TowerContainer _target;
        private void OnEnable()
        {
            _target = (target as TowerContainer);
        }


        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button(nameof(_target._GenerateTowersDataJson)))
            {
                _target._GenerateTowersDataJson();
            }
        }
    }
#endif
}