using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace _DiceTower.Scripts.DataClasses.DataScriptables
{
    [CreateAssetMenu(fileName = "TowerContainer", menuName = "DiceTowerScriptables/TowerContainer", order = 1)]
    public class TowerContainer : ScriptableObject
    {
        public List<TowerMap> towers;
    }
}