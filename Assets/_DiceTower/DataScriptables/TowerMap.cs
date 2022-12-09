using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TowerMap", menuName = "DiceTowerScriptables/TowerMap", order = 1)]
public class TowerMap : ScriptableObject
{
    public List<RoomData> rooms;
}