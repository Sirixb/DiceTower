using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MapUILevel : MonoBehaviour
{
    private int index;

    public event Action<int> OnLevelSelected;

    [SerializeField] private TMP_Text roomName;

    public void SetLevel(int index, RoomData roomData)
    {
        this.index = index;
        roomName.text = roomData.RoomType.ToString();
    }

    public void SelectLevel()
    {
        OnLevelSelected?.Invoke(index);
    }
}