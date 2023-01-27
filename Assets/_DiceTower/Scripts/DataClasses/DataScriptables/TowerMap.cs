using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace _DiceTower.Scripts.DataClasses.DataScriptables
{
    [CreateAssetMenu(fileName = "TowerMap", menuName = "DiceTowerScriptables/TowerMap", order = 1)]
    public class TowerMap : ScriptableObject
    {
        public string id;
        [FormerlySerializedAs("layers")] public List<TowerLayer> floors;

#if UNITY_EDITOR
        [Sirenix.OdinInspector.Button]
        public void CreateConnections()
        {
            for (int i = 0; i < floors.Count - 1; i++)
            {
                for (int j = 0; j < floors[i].RoomData.Count; j++)
                {
                    float multiplier = (float)floors[i + 1].RoomData.Count / floors[i].RoomData.Count;
                    int connectionAmount = Mathf.CeilToInt(multiplier);
                    floors[i].RoomData[j].connections = new List<int>();
                    //THIS CREATE ONLY SOME CONNECTIONS THAT NOT CROSS EACH OTHER
                    for (int k = 0; k < connectionAmount; k++)
                    {
                        floors[i].RoomData[j].connections.Add(Mathf.FloorToInt(multiplier * j) + k);
                    }

                    // //THIS CREATE ALL CONNECTIONS
                    // for (int k = 0; k < layers[i + 1].RoomData.Count; k++)
                    // {
                    //     layers[i].RoomData[j].connections.Add(k);
                    // }
                }
            }

            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }
        


        [Sirenix.OdinInspector.Button]
        public void GenerateJson()
        {
            id = name;
            string json = JsonUtility.ToJson(this);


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