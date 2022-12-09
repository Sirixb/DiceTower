using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapUI : MonoBehaviour
{
    [SerializeField] private GameObject roomsContainer;
    [SerializeField] private MapUILevel levelPrefab;
    private List<MapUILevel> levels;
    public event Action<int> OnLevelSelected;

    public void CreateMap(TowerMap map)
    {
        DestroyRooms();
        for (int i = 0; i < map.rooms.Count; i++)
        {
            levels.Add(Instantiate(levelPrefab, roomsContainer.transform));
            levels[^1].SetLevel(i,map.rooms[i]);
            levels[^1].OnLevelSelected += SelectLevel;
        }
    }

    private void SelectLevel(int level)
    {
        OnLevelSelected?.Invoke(level);
    }

    private void DestroyRooms()
    {
        if (levels == null) levels = new List<MapUILevel>();
        for (int i = 0; i < levels.Count; i++)
        {
            Destroy(levels[i].gameObject);
        }
    }
}