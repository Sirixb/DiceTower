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
        [SerializeField] private Button _towerSelectionBackButton;
        [SerializeField] private TextMeshProUGUI _dialogueText;
        [SerializeField] private Image _screenBlockerImage;
        [SerializeField] private RectTransform _dialogueFrameContainer;
        [SerializeField] private Image _mentorImage;

        [SerializeField] private FTUEDialogueUIControl _dialogueControl;
        [SerializeField] private Sprite[] _mentorSprites;


        [SerializeField] public FTUEDialogueUIControl DialogueControl => _dialogueControl;
        [SerializeField] private RectTransform _handCursor;

        public void Init()
        {
            //_dialogueControl.Init();
        }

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

        public void GoToTowerSelectionScreen()
        {
            _screenManager.GoTo(ScreenCategory.TowerSelection);
        }

        public void ShowHandCursor(Vector2 position)
        {
            _handCursor.gameObject.SetActive(true);
            _handCursor.anchoredPosition = position;
        }

        public void HideHandCursor()
        {
            _handCursor.gameObject.SetActive(false);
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
