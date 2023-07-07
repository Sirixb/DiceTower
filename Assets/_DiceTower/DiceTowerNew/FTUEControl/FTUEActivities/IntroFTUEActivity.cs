using Doozy.Runtime.UIManager.Components;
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
        [SerializeField] private Button _playerBagCloseButton;
        [SerializeField] private Button _playerBagButton;
        [SerializeField] private Button _closeBagButton;
        [SerializeField] private Button _openPlayerBagButton;

        private int _dialogeIndex = 0;
        private DialoguePosition _dialogeFramePos;

        protected override void Config(out Func<Action, IEnumerator>[] steps)
        {
            steps = new Func<Action, IEnumerator>[]
            {
                Intro,
                ShowFirstTower,
                ShowLevelSelectionNoDialogue,
                ShowPlayerBagExplanation,
                ShowPlayerBagExplanation2,
                ShowAskToClosePlayerBag,
                ShowAbleToSelectLevel
            };
        }

        private IEnumerator Intro(Action onExitStep)
        {
            Mediator.GoToTowerSelectionScreen();

            Debug.Log("Start intro");
            OnNextDialoge();

            yield return null;
            Mediator.BackButtonEnable(false);

            Mediator.DialogueButton.onClick.AddListener(() =>
            {

                onExitStep();
            });

        }


        private IEnumerator ShowFirstTower(Action onExitStep)
        {
            Debug.Log("First tower");
            Mediator.DialogueButton.onClick.RemoveAllListeners();
            _towerButton.onClick.RemoveAllListeners();

            // Show tower icon.
            // Tower dialogue
            _towerButton.gameObject.SetActive(true);
            Mediator.DisableDialogue();

            OnNextDialoge();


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

        private IEnumerator ShowLevelSelectionNoDialogue(Action onExitStep)
        {
            Debug.Log("Level Selection");

            _towerButton.onClick.RemoveAllListeners();

            //Mediator.ScreenBlockerEnable(false);
            Mediator.DisableDialogue();

            yield return new WaitForSeconds(1);

            OnNextDialoge();

            _towerButton.onClick.AddListener(() =>
            {
                _towerButton.onClick.RemoveAllListeners();

                OnNextDialoge();
            });


            _playerBagButton.onClick.AddListener(() =>
            {
                onExitStep();
            });

            yield return null;
        }

        private IEnumerator ShowPlayerBagExplanation(Action onExitStep)
        {
            OnNextDialoge();

            Mediator.DialogueButton.onClick.RemoveAllListeners();

            Mediator.DialogueButton.onClick.AddListener(() =>
            {
                onExitStep();
            });

            yield return null;
        }

        private IEnumerator ShowPlayerBagExplanation2(Action onExitStep)
        {
            Mediator.DialogueButton.onClick.RemoveAllListeners();

            Mediator.DialogueButton.onClick.AddListener(() => 
            {
                onExitStep();
            });

            OnNextDialoge();

            yield return null;
        }

        private IEnumerator ShowAskToClosePlayerBag(Action onExitStep)
        {
            OnNextDialoge();

            Mediator.DialogueButton.onClick.RemoveAllListeners();

            _closeBagButton.gameObject.SetActive(true);
            _closeBagButton.onClick.AddListener(() => 
            {
                _closeBagButton.gameObject.SetActive(false);
                onExitStep();
            });

            yield return null;
        }

        private IEnumerator ShowAbleToSelectLevel(Action onExitStep)
        {
            Mediator.DisableDialogue();
            _closeBagButton.onClick.RemoveAllListeners();
            _openPlayerBagButton.gameObject.SetActive(false);
            _closeBagButton.gameObject.SetActive(true);
            Mediator.ScreenBlockerEnable(false);

            var selectedLevelButton = GameObject.Find("Row:0_Floor:0").GetComponent<Button>();

            selectedLevelButton.onClick.AddListener(() =>
            {
                selectedLevelButton.onClick.RemoveAllListeners();
                Debug.Log("End");
                onExitStep();
            });

            yield return null;
        }

        private void A()
        {
            Debug.Log("End");
        }

        private void OnNextDialoge()
        {
            Mediator.SetDialogue(Data.Dialogue.Texts[_dialogeIndex++], _dialogeFramePos);
        }

        public override void OnFTUEActivityExit()
        {

        }
    }
}