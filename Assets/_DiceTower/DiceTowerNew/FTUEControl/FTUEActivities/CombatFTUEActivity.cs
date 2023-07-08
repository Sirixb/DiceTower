using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class CombatFTUEActivity : FTUEActivtyBase<CombatFTUEData>
    {
        private int _dialogeIndex = 0;

        protected override void Config(out Func<Action, IEnumerator>[] steps)
        {
            steps = new Func<Action, IEnumerator>[]
            {
                Intro,
                Second,
                ShowAskToSwipe,
                ShowBadStart,
                ShowDoubleYourBet
            };
        }

        private IEnumerator Intro(Action onExitStep)
        {
            OnNextDialoge();

            yield return null;
            Mediator.BackButtonEnable(false);
            Mediator.ScreenBlockerEnable(true);

            Mediator.DialogueButton.onClick.AddListener(() =>
            {

                onExitStep();
            });
        }

        private IEnumerator Second(Action onExitStep)
        {
            OnNextDialoge();

            yield return null;
            Mediator.ScreenBlockerEnable(true);
        }

        private IEnumerator ShowAskToSwipe(Action onExitStep)
        {
            OnNextDialoge();

            Mediator.DialogueButton.onClick.RemoveAllListeners();

            yield return null;
            Mediator.ScreenBlockerEnable(false);

            while (true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Mediator.DisableDialogue();
                    onExitStep();
                }
                yield return null;
            }
        }

        private IEnumerator ShowBadStart(Action onExitStep)
        {
            ListenToEvent(Event.OnPlayerDiceThrown, _=>
            {
                Mediator.ScreenBlockerEnable(true);
                OnNextDialoge();

                Mediator.DialogueButton.onClick.AddListener(() => 
                {
                    onExitStep();
                });

                Time.timeScale = 0;
            });

            yield return null;
        }

        private IEnumerator ShowDoubleYourBet(Action onExitStep)
        {
            Mediator.ScreenBlockerEnable(false);
            Mediator.DisableDialogue();

            Mediator.DialogueButton.onClick.RemoveAllListeners();
            Time.timeScale = 1;

            var canHide = false;

            ListenToEvent(Event.OnDicePairingEnd, _ =>
            {
                OnNextDialoge();
                Debug.Log("Pairing end");

                canHide = true;

            });

            while (true)
            {
                if(canHide && Input.GetMouseButtonDown(0))
                {
                    Mediator.DisableDialogue();

                    onExitStep();
                }
                yield return null;
            }
        }


        private void OnNextDialoge(DialoguePosition framePos = DialoguePosition.Top)
        {
            Mediator.SetDialogue(Data.Dialogue.Texts[_dialogeIndex++], framePos);
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();

        }
    }
}