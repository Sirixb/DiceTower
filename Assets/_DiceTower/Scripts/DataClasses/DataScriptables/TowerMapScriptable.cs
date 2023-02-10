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
        // [Sirenix.OdinInspector.Button]
        // public void CreateConnections()
        // {
        //     for (int i = 0; i < towerMap.floors.Count - 1; i++)
        //     {
        //         for (int j = 0; j < towerMap.floors[i].RoomData.Count; j++)
        //         {
        //             float multiplier = (float)towerMap.floors[i + 1].RoomData.Count / towerMap.floors[i].RoomData.Count;
        //             int connectionAmount = Mathf.CeilToInt(multiplier);
        //             towerMap.floors[i].RoomData[j].connections = new List<int>();
        //             //THIS CREATE ONLY SOME CONNECTIONS THAT NOT CROSS EACH OTHER
        //             for (int k = 0; k < connectionAmount; k++)
        //             {
        //                 towerMap.floors[i].RoomData[j].connections.Add(Mathf.FloorToInt(multiplier * j) + k);
        //             }
        //
        //             // //THIS CREATE ALL CONNECTIONS
        //             // for (int k = 0; k < layers[i + 1].RoomData.Count; k++)
        //             // {
        //             //     layers[i].RoomData[j].connections.Add(k);
        //             // }
        //         }
        //     }
        //
        //     EditorUtility.SetDirty(this);
        //     AssetDatabase.SaveAssets();
        // }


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