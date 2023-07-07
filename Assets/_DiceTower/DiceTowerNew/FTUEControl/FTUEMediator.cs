using PlayFab.EconomyModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    // This class will take the heavy duty of simplifying the communication between FTUE system and rest of the game systems.
    public class FTUEMediator : MonoBehaviour
    {
        [SerializeField] private GameplayManager _gameplayManager;
        [SerializeField] private ScreenManager _screenManager;
        [SerializeField] private TowerSelectionUIControl _towerSelection;
        [SerializeField] private HomeController _homeController;
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _dialogueButton;
        [SerializeField] private TextMeshProUGUI _dialogueText;

        public Button DialogueButton => _dialogueButton;

        public void GoToBattleScreen()
        {

        }

        public void GoToHomeScreen()
        {
            _screenManager.GoTo(ScreenCategory.Home);
        }

        public void _OnGoToLevelSelection()
        {
            _towerSelection.Init(null, null);
            _towerSelection.OnTowerSelected(0);
            _towerSelection.OnPlayTower(0);

            _homeController._Game();
            _backButton.gameObject.SetActive(false);
        }

        public void SetDialogueText(string txt)
        {
            _dialogueText.text = txt;
        }

        public void GoToTowerSelectionScreen()
        {
            _screenManager.GoTo(ScreenCategory.TowerSelection);
        }

        public void GoToUpgradeScreen()
        {
            _screenManager.GoTo(ScreenCategory.Upgrade);
        }
    }
}
