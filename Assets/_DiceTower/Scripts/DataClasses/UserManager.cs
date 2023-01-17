using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using UnityEngine;

public class UserManager : SingletonMonoBehaviour<UserManager>
{
    private int _selectedTower;


    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public void SelectTower(int selectedTower)
    {
        _selectedTower = selectedTower;
    }

    public int GetSelectedTower()
    {
        return _selectedTower;
    }
}