using System;
using System.Collections.Generic;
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

        public void SetLevels(TowerContainer mainRoadTowers, int index)
        {
            for (int j = 0; j < mainRoadTowers.towers.Count || j < _towerHomeUI.Count; j++)
            {
                if (j <= _towerHomeUI.Count)
                {
                    _towerHomeUI.Add(Instantiate(towerUIPrefab, towerContainer));
                    _towerHomeUI[j].gameObject.SetActive(true);
                }

                if (j >= mainRoadTowers.towers.Count)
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