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

        [SerializeField] private List<TowersButtonWithKeys> TowersButtons;

        [System.Serializable]
        public class TowersButtonWithKeys
        {
            public GameObject Tower;
            public GameObject TowerLocked;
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
            int currentPlayerKeys = PlayerPrefs.GetInt("Keys", 0);
            for (int i = 0; i < TowersButtons.Count; i++)
            {
                TowerUI towerUi = TowersButtons[i].Tower.GetComponent<TowerUI>();
                if (towerUi?.NecesaryKeys <= currentPlayerKeys)
                {
                    TowersButtons[i].TowerLocked.SetActive(false);
                    TowersButtons[i].Tower.SetActive(true);
                }
                else
                {
                    TowersButtons[i].Tower.SetActive(false);
                    TowersButtons[i].TowerLocked.SetActive(true);
                }
            };
        }

        public void OnTowerSelected(int towerIndex)
        {
            ShowScreen(Screen.TowerSelected);

            _towerSelected.SetTower(towerIndex);
        }

        public void OnPlayTower(int towerIndex)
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
