using Doozy.Runtime.UIManager.Components;
using Doozy.Runtime.UIManager.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class UpgradeFTUEActivity : FTUEActivtyBase<UpgradeFTUEData>
    {
        public override string Name => Consts.IDs.FTUE.UpgradeStepName;

        [SerializeField] private Button _upgradeButton;
        [SerializeField] private HomeController _home;
        [SerializeField] private UIContainer _upgradeUIContainer;
        [SerializeField] private Button _itemButton;

        [SerializeField] private Image _fakeItemContainerImage;
        [SerializeField] private Image _fakeItemContainerBackground;

        [SerializeField] private Image _realItemContainerImage; //Container_Item_Equipment_Upgrade.
        [SerializeField] private Image _realItemContainerBackground;
        [SerializeField] private RectTransform _upgradeWindowCloseButton;
        [SerializeField] private Canvas _pvpCanvas;

        [SerializeField] private UIButton _onUpgradeButton;

        [SerializeField] private UITab _homeTab;
        [SerializeField] private UITab _upgradeTab;

        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                ShowHandUpgradeMoveUpgradeScreen,
                ShowUpgradeSword,
                ShowOnUpgradedSword,
                ShowFinal
            };

            _itemButton.gameObject.SetActive(false);
        }

        private async Task Intro()
        {
            _homeTab.interactable = false;
            _upgradeTab.interactable = false;

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            Mediator.ScreenBlockerEnable(true);

            //Time.timeScale = 0;
            OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Center);

            var cont = false;

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
            {
                Mediator.ScreenBlockerEnable(false);
                Mediator.DialogueControl.Hide();

                cont = true;

                await OnNextStep();
            });
        }

        private async Task ShowHandUpgradeMoveUpgradeScreen()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.ScreenBlockerEnable(true);

            _upgradeButton.gameObject.SetActive(true);

            _upgradeButton.onClick.AddListener(OnShowUpgradeScreen);


            void OnShowUpgradeScreen()
            {
                _upgradeButton.onClick.RemoveAllListeners();

                _upgradeButton.gameObject.SetActive(false);

                _upgradeUIContainer.Show();

                _home.GoToUpgradeScreen();

                OnNextStep();
            }
        }

        private async Task ShowUpgradeSword()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.ScreenBlockerEnable(true);

            await Task.Delay(300);
            OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

            Mediator.ShowHandCursor(new Vector2(-68f, 386));

            _fakeItemContainerImage.sprite = _realItemContainerImage.sprite;
            _fakeItemContainerBackground.sprite = _realItemContainerBackground.sprite;
            var buttonRect = ((RectTransform)_itemButton.transform);

            //buttonRect.anchoredPosition = ;//_pvpCanvas.transform.worldToLocalMatrix * ((RectTransform)_realItemContainerImage.transform.parent).anchoredPosition;

            _itemButton.gameObject.SetActive(true);

            _itemButton.onClick.AddListener(OnOpenUpgradeWindow);

            void OnOpenUpgradeWindow()
            {
                _itemButton.onClick.RemoveAllListeners();
                Mediator.ShowHandCursor(new Vector2(169, -601));
                _upgradeWindowCloseButton.gameObject.SetActive(false);
                _itemButton.gameObject.SetActive(false);

                OnNextStep();
            }
        }

        private async Task ShowOnUpgradedSword()
        {
            Mediator.ScreenBlockerEnable(false);
            
            Mediator.DialogueControl.Hide();

            _onUpgradeButton.behaviours.AddBehaviour(Doozy.Runtime.UIManager.UIBehaviour.Name.PointerClick).Event.AddListener(() =>
            {
                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
                Mediator.ScreenBlockerEnable(true);
                Mediator.HideHandCursor();

                OnShowNextDialoge(MentorState.Happy, DialoguePosition.Bottom);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
                {
                    OnNextStep();
                });
            });
        }

        private async Task ShowFinal()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.ScreenBlockerEnable(true);
            Mediator.HideHandCursor();

            OnShowNextDialoge(MentorState.Happy, DialoguePosition.Bottom);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
            {
                Mediator.ScreenBlockerEnable(false);
                Mediator.DialogueControl.Hide();

                _upgradeWindowCloseButton.gameObject.SetActive(true);

                _homeTab.interactable = true;
                _upgradeTab.interactable = true;

                Mediator.BackButtonEnable(true);

                OnNextStep();
            });
        }
    }
}
