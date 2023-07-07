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
        [SerializeField] private Image _screenBlockerImage;
        [SerializeField] private GameObject _cartelUI;
        [SerializeField] private GameObject _hand;

        private int _dialogeIndex = 0;
    
        protected override void Config(out Func<Action, IEnumerator>[] steps)
        {
            steps = new Func<Action, IEnumerator>[]
            {
                Intro,
                ShowFirstTower,
                ShowLevelSelectionNoDialogue,
                ShowPlayerBagExplanation
            };
        }

        private IEnumerator Intro(Action onExitStep)
        {
            Mediator.DialogueButton.onClick.AddListener(OnNextDialoge);

            OnNextDialoge();

            void OnNextDialoge()
            {
                Mediator.SetDialogueText(Data.Dialogue.Texts[_dialogeIndex++]);
            }

            Debug.Log("Start intro");
            // Go to tower selection screen.
            // Salutate player dialogue
            yield return null;

            Mediator.GoToTowerSelectionScreen();
        }

        private IEnumerator ShowFirstTower(Action onExitStep)
        {
            // Show tower icon.
            // Tower dialogue
            yield return null;
        }

        private IEnumerator ShowLevelSelectionNoDialogue(Action onExitStep)
        {
            yield return null;
        }

        private IEnumerator ShowPlayerBagExplanation(Action onExitStep)
        {
            yield return null;
        }

        private IEnumerator ShowSelectLevel(Action onExitStep)
        {
            yield return null;
        }

        public override void OnFTUEActivityExit()
        {

        }
    }
}