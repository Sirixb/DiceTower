using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class IntroFTUEActivity : FTUEActivtyBase<IntroFTUEData>
    {
        [SerializeField] private Button _towerButton;
        [SerializeField] private ScrollRect _scroll;

        [SerializeField] private GameObject _towerList;
        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                ShowRaidFirstTower,
                ShowAbleToSelectLevel
            };

        }

        private async Task Intro()
        {
            OnStartRecordStep();

            _scroll.enabled = false;

            PlayerPrefs.SetInt("CombatCounter", 0);

            if (gameObject.activeInHierarchy)
            {
                try
                {
                    Mediator.GoToTowerSelectionScreen();

                    _towerList.SetActive(false);

                    Debug.Log("Start intro");
                    OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

                    //yield return null;
                    Mediator.BackButtonEnable(false);

                    Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                    {
                        OnPlayfabSendStep(Consts.IDs.FTUE.IntroSteps.TutorialStart);

                        Debug.Log("Click");
                        await OnNextStep();
                    });
                }
                catch (Exception e)
                {
                    Debug.LogError(e.ToString());
                    throw;
                }
            }

        }

        private async Task ShowRaidFirstTower()
        {
            OnStartRecordStep();

            if (gameObject.activeInHierarchy)
            {
                Debug.Log("First tower");
                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
                _towerButton.onClick.RemoveAllListeners();

                Mediator.ShowHandCursor(new Vector2(371, -770));

                // Show tower icon.
                // Tower dialogue
                _towerButton.interactable = true;
                Mediator.DialogueControl.Hide();

                OnShowNextDialoge(MentorState.Happy, DialoguePosition.Center);


                _towerButton.onClick.AddListener(async () =>
                {
                    Mediator._OnGoToLevelSelection();
                    _towerButton.gameObject.SetActive(false);
                    OnPlayfabSendStep(Consts.IDs.FTUE.IntroSteps.SelectTower);

                    await OnNextStep();
                });
            }
        }

        private async Task ShowAbleToSelectLevel()
        {
            OnStartRecordStep();

            if (gameObject.activeInHierarchy)
            {
                Mediator.ShowHandCursor(new Vector2(124, -837));

                Mediator.DialogueControl.Hide();
                Mediator.ScreenBlockerEnable(false);

                await Task.Delay(30);

                var selectedLevelButton = GameObject.Find("Row:0_Floor:0").GetComponent<Button>();

                selectedLevelButton.onClick.AddListener(async () =>
                {
                    OnPlayfabSendStep(Consts.IDs.FTUE.IntroSteps.SelectLevel);

                    Mediator.HideHandCursor();

                    selectedLevelButton.onClick.RemoveAllListeners();
                    Debug.Log("End");
                    _towerList.SetActive(true);

                    _scroll.enabled = true;

                    await OnNextStep();
                });
            }
        }

    }
}