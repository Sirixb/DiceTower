using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class IntroFTUEActivity : FTUEActivtyBase<IntroFTUEData>
    {
        [SerializeField] private Button _towerButton;

        protected override void Config(out Func<Action, IEnumerator>[] steps)
        {
            steps = new Func<Action, IEnumerator>[]
            {
                Intro,
                ShowRaidFirstTower,
                ShowAbleToSelectLevel
            };
        }

        private IEnumerator Intro(Action onExitStep)
        {
            Mediator.GoToTowerSelectionScreen();

            Debug.Log("Start intro");
            OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

            yield return null;
            Mediator.BackButtonEnable(false);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
            {

                onExitStep();
            });

        }

        private IEnumerator ShowRaidFirstTower(Action onExitStep)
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


            _towerButton.onClick.AddListener(() =>
            {
                Mediator._OnGoToLevelSelection();
                _towerButton.gameObject.SetActive(false);

                onExitStep();
            });

            // Go to tower selection screen.
            // Salutate player dialogue
            yield return null;
        }


        private IEnumerator ShowAbleToSelectLevel(Action onExitStep)
        {
            Mediator.ShowHandCursor(new Vector2(124, -837));


            Mediator.DialogueControl.Hide();
            Mediator.ScreenBlockerEnable(false);

            yield return null;

            var selectedLevelButton = GameObject.Find("Row:0_Floor:0").GetComponent<Button>();

            selectedLevelButton.onClick.AddListener(() =>
            {
                Mediator.HideHandCursor();

                selectedLevelButton.onClick.RemoveAllListeners();
                Debug.Log("End");
                onExitStep();
            });

            yield return null;
        }

        

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();


        }
    }
}