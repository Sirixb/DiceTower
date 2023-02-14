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

        
        /// <summary>
        /// SetLevels instantiates TowerHomeUI prefabs and sets them active.
        /// It also sets the HorizontalScrollSnap component to the specified index.
        /// </summary>
        /// <param name="towerData">Data of towers.</param>
        /// <param name="index">Index of the scroll snap.</param>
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
        /// <summary>
        /// OnSelectTower is an event handler for the HorizontalScrollSnap component which invokes the SelectTower event.
        /// </summary>
        /// <param name="towerIndex">Index of the selected tower.</param>
        public void OnSelectTower(int towerIndex)
        {
            // Debug.Log($"Tower index = {towerIndex}");
            SelectTower?.Invoke(towerIndex);
        }
    }
}