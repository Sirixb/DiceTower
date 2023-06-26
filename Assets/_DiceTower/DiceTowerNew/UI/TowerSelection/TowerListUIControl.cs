using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class TowerListUIControl : MonoBehaviour
    {
        [SerializeField] private TowerUI[] _towersButtons;


        public void Init(Action<int> callback)
        {
            for (int i = 0; i < _towersButtons.Length; i++)
            {
                var index = i;

                var towerUI = _towersButtons[i];

                towerUI.Init(null);

                int towerId = i;
                towerUI.OnClick = () =>
                {
                    callback(index);
                    PlayerPrefs.SetInt("Dungeon", towerId);
                };
            }
        }
    }
}