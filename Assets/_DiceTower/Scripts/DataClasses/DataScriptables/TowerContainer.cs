using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;


namespace _DiceTower.Scripts.DataClasses.DataScriptables
{
    [CreateAssetMenu(fileName = "TowerContainer", menuName = "DiceTowerScriptables/TowerContainer", order = 1)]
    public class TowerContainer : ScriptableObject
    {
        [FormerlySerializedAs("towers")] public List<TowerMap> mainRoadTowers;
        public List<TowerMap> eventTowers;

#if UNITY_EDITOR

        [Sirenix.OdinInspector.Button]
        public void GenerateTowersDataJson()
        {
            TowersData towersData = new TowersData();
            for (int i = 0; i < mainRoadTowers.Count; i++)
            {
                if (!string.IsNullOrEmpty(mainRoadTowers[i].id))
                {
                    towersData.MainRoadTowers.Add(new TowerData(mainRoadTowers[i].id));
                }
            }
            for (int i = 0; i < eventTowers.Count; i++)
            {
                if (!string.IsNullOrEmpty(eventTowers[i].id))
                {
                    towersData.EventTowers.Add(new TowerData(eventTowers[i].id));
                }
            }

            string json = JsonUtility.ToJson(towersData);


            string path = $"{Application.dataPath}/_DiceTower/Jsons/TowersData.txt";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
        }
#endif
    }
}