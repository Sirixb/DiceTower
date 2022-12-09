using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    [SerializeField] private MapCreator _mapCreator;

    [SerializeField] private MapUI mapUI;

    //TODO 
    [SerializeField] private List<TowerMap> towerMaps;
    public event Action<RoomData> OnLevelSelected;

    public void InitializeMap()
    {
        mapUI.CreateMap(towerMaps[0]);
        mapUI.OnLevelSelected += SelectLevel;
    }

    public RoomData GetRoomData(int towerIndex, int roomIndex)
    {
        return towerMaps[towerIndex].rooms[roomIndex];
    }

    private void SelectLevel(int level)
    {
        OnLevelSelected?.Invoke(towerMaps[0].rooms[level]);
    }
}