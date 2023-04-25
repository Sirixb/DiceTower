using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using UnityEngine;

public class UserManager : SingletonMonoBehaviour<UserManager>
{
    private int _selectedTower;


    public override void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        base.Awake();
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