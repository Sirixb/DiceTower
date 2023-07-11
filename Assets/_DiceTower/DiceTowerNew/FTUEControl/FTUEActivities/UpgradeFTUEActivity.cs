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
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private HomeController _home;

        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                ShowHandUpgrade
            };
        }

        private async Task Intro()
        {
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

        private async Task ShowHandUpgrade()
        {
            Debug.Log("Show hand");
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.ScreenBlockerEnable(true);

            _upgradeButton.gameObject.SetActive(true);

            _upgradeButton.onClick.AddListener(OnShowUpgradeScreen);

            void OnShowUpgradeScreen()
            {
                _upgradeButton.onClick.RemoveAllListeners();

                _upgradeButton.gameObject.SetActive(false);

                _home.GoToUpgradeScreen();
            }



        }
    }
}
