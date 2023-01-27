using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace _DiceTower.Scripts.HomeScripts.HomeUI
{
    public class MainUI : MonoBehaviour
    {
        [SerializeField] private TowerHomeUI towerUIPrefab;
        [SerializeField] private Transform towerContainer;
        [SerializeField] private HorizontalScrollSnap scrollSnap;
        private List<TowerHomeUI> _towerHomeUI = new List<TowerHomeUI>();

        public event Action<int> SelectTower;


        // Update is called once per frame
        void Update()
        {
        }

        public void SetLevels(TowersData towerData, int index)
        {
            for (int j = 0; j < towerData.MainRoadTowers.Count || j < _towerHomeUI.Count; j++)
            {
                if (j <= _towerHomeUI.Count)
                {
                    _towerHomeUI.Add(Instantiate(towerUIPrefab, towerContainer));
                    _towerHomeUI[j].gameObject.SetActive(true);
                }

                if (j >= towerData.MainRoadTowers.Count)
                {
                    _towerHomeUI[j].gameObject.SetActive(false);
                }
            }

            scrollSnap.UpdateLayout();
            scrollSnap.GoToScreen(0, true);
            //scrollSnap.OnSelectionChangeEndEvent.AddListener(OnSelectTower);
            scrollSnap.OnSelectionPageChangedEvent.AddListener(OnSelectTower);
        }

        public void OnSelectTower(int towerIndex)
        {
            // Debug.Log($"Tower index = {towerIndex}");
            SelectTower?.Invoke(towerIndex);
        }
    }
}