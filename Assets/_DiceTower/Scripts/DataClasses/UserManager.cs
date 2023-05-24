using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DiceTower
{
    // Create GameObject
    public class UserManager : MonoBehaviour
    {
        private int _selectedTower;

        public void Awake()
        {
            DontDestroyOnLoad(gameObject);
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
}