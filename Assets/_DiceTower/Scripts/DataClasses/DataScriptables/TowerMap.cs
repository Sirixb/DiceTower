using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace _DiceTower.Scripts.DataClasses.DataScriptables
{
    [CreateAssetMenu(fileName = "TowerMap", menuName = "DiceTowerScriptables/TowerMap", order = 1)]
    public class TowerMap : ScriptableObject
    {
        public string id;
        public List<TowerLayer> layers;

#if UNITY_EDITOR
        [Sirenix.OdinInspector.Button]
        public void CreateConnections()
        {
            for (int i = 0; i < layers.Count - 1; i++)
            {
                for (int j = 0; j < layers[i].RoomData.Count; j++)
                {
                    int connectionAmount = 1 + (layers[i].RoomData.Count / layers[i + 1].RoomData.Count);
                    layers[i].RoomData[j].connections = new List<int>();
                    //THIS CREATE ALL CONNECTIONS
                    for (int k = 0; k < layers[i + 1].RoomData.Count; k++)
                    {
                        layers[i].RoomData[j].connections.Add(k);
                    }
                }
            }

            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }
#endif
    }
}