using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public enum DialoguePosition
    {
        Top,
        MiddleLeft,
        MiddleRight,

    }
    // This class will take the heavy duty of simplifying the communication between FTUE system and rest of the game systems.
    public class FTUEMediator : MonoBehaviour
    {
        [SerializeField] private GameplayManager _gameplayManager;
        [SerializeField] private ScreenManager _screenManager;
        [SerializeField] private TowerSelectionUIControl _towerSelection;
        [SerializeField] private HomeController _homeController;
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _towerSelectionBackButton;
        [SerializeField] private Button _dialogueButton;
        [SerializeField] private TextMeshProUGUI _dialogueText;
        [SerializeField] private Image _screenBlockerImage;
        [SerializeField] private RectTransform _dialogueFrameContainer;
        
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
            BackButtonEnable(false);
        }

        public void SetDialogue(string txt, DialoguePosition position)
        {
            if (!_dialogueFrameContainer.gameObject.activeInHierarchy)
            {
                _dialogueFrameContainer.gameObject.SetActive(true);
            }

            switch (position)
            {
                case DialoguePosition.Top:
                    break;
                case DialoguePosition.MiddleLeft:
                    _dialogueFrameContainer.anchoredPosition = new Vector2();

                    break;
                case DialoguePosition.MiddleRight:
                    break;
            }

            _dialogueText.text = txt;
        }

        public void DisableDialogue()
        {
            _dialogueFrameContainer.gameObject.SetActive(false);
        }

        public void GoToTowerSelectionScreen()
        {
            _screenManager.GoTo(ScreenCategory.TowerSelection);
        }

        public void GoToUpgradeScreen()
        {
            _screenManager.GoTo(ScreenCategory.Upgrade);
        }

        public void ScreenBlockerEnable(bool enable)
        {
            _screenBlockerImage.gameObject.SetActive(enable);
        }

        public void BackButtonEnable(bool enable)
        {
            _towerSelectionBackButton.gameObject.SetActive(enable);
            _backButton.gameObject.SetActive(enable);
        }
    }
}
