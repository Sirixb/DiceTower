using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;

namespace DiceTowerNew
{
    public class TowerSelectionUIControl : MonoBehaviour
    {
        private enum Screen
        {
            TowerList,
            TowerSelected,
            TowerMap
        }

        [SerializeField] private TowerListUIControl _towerListUi;
        [SerializeField] private TowerSelectedUI _towerSelected;
        [SerializeField] private TowerMapUI _towerMapUI;
        [SerializeField] private GameObject backButton;
        [SerializeField] private GameObject popUpRejected;

        // Test, remove this method.
        private void Awake()
        {
        }

        private void OnEnable()
        {
            Init(null, null);
            backButton.SetActive(true);
        }

        private void OnDisable()
        {
            backButton.SetActive(false);
        }

        public void Init(ClientMsgSender netSender, GameAssetsManager assetManager)
        {
            gameObject.SetActive(true);
            _towerListUi.Init(OnTowerSelected);
            _towerSelected.OnPlayTower = OnPlayTower;
            ShowScreen(Screen.TowerList);

        }

        private void OnTowerSelected(int towerIndex)
        {
            ShowScreen(Screen.TowerSelected);

            _towerSelected.SetTower(towerIndex);
        }

        private void OnPlayTower(int towerIndex)
        {
            ShowScreen(Screen.TowerMap);
        }

        private void ShowScreen(Screen screen)
        {
            switch (screen)
            {
                case Screen.TowerList:
                    _towerListUi.gameObject.SetActive(true);
                    _towerSelected.gameObject.SetActive(false);
                    _towerMapUI.gameObject.SetActive(false);
                    break;
                case Screen.TowerSelected:
                    _towerListUi.gameObject.SetActive(false);
                    _towerSelected.gameObject.SetActive(true);
                    _towerMapUI.gameObject.SetActive(false);
                    break;
                case Screen.TowerMap:
                    _towerListUi.gameObject.SetActive(false);
                    _towerSelected.gameObject.SetActive(false);
                    _towerMapUI.gameObject.SetActive(true);
                    gameObject.SetActive(false);
                    break;
            }
        }
    }
}
