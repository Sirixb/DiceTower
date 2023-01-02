using System.Collections.Generic;
using UnityEngine;

namespace _DiceTower.Scripts.DataClasses.DataScriptables
{
    [CreateAssetMenu(fileName = "TowerMap", menuName = "DiceTowerScriptables/TowerMap", order = 1)]
    public class TowerMap : ScriptableObject
    {
        public List<RoomData> rooms;

        public List<TowerLayer> layers;
    }
}