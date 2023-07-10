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
        protected override void Config(out Func<Action, IEnumerator>[] steps)
        {
            steps = new Func<Action, IEnumerator>[]
            {
                Intro,
                Second,
                ShowAskToSwipe,
                ShowBadStart,
                ShowDoubleYourBet,
                ShowOnWinBattle,
                ShowWinBattleNextText,
                ShowWinBattleFinalText
            };
        }

        private IEnumerator Intro(Action onExitStep)
        {
            OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

            yield return null;
            Mediator.BackButtonEnable(false);
            Mediator.ScreenBlockerEnable(true);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
            {

                onExitStep();
            });
        }

        private IEnumerator Second(Action onExitStep)
        {
            OnShowNextDialoge(MentorState.Happy, DialoguePosition.Center);

            yield return null;
            Mediator.ScreenBlockerEnable(true);
        }

        private IEnumerator ShowAskToSwipe(Action onExitStep)
        {
            OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            yield return null;
            Mediator.ScreenBlockerEnable(false);

            while (true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Mediator.DialogueControl.Hide();
                    onExitStep();
                }
                yield return null;
            }
        }

        private IEnumerator ShowBadStart(Action onExitStep)
        {
            ListenToEvent(GameEvent.OnDicePairingEnd, ShowBad);

            void ShowBad(object msg)
            {
                Mediator.ScreenBlockerEnable(true);
                OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
                {
                    onExitStep();
                });

                UnlistenEvent(GameEvent.OnDicePairingEnd, ShowBad);
            }

            yield return null;
        }

        private IEnumerator ShowDoubleYourBet(Action onExitStep)
        {
            Mediator.ScreenBlockerEnable(false);
            Mediator.DialogueControl.Hide();

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            Debug.LogError("TODO");
            OnShowTooltip(4, new PositionConfig(), default);

            while (true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Mediator.DialogueControl.Hide();

                    onExitStep();
                }
                yield return null;
            }
        }

        private IEnumerator ShowOnWinBattle(Action onExitStep)
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            ListenToEvent(GameEvent.OnCombatWin, _ =>
            {
                OnShowNextDialoge( MentorState.Cocky, DialoguePosition.Bottom);
                Mediator.ScreenBlockerEnable(true);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
                {
                    onExitStep();
                });
            });

            yield return null;
        }

        private IEnumerator ShowWinBattleNextText(Action onExitStep)
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            OnShowNextDialoge(MentorState.Happy, DialoguePosition.Bottom);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
            {
                onExitStep();
            });

            yield return null;
        }

        private IEnumerator ShowWinBattleFinalText(Action onExitStep)
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.DialogueControl.DialogueButton.onClick.AddListener(FinalTex);

            void FinalTex()
            {
                Mediator.DialogueControl.Hide();
                Mediator.ScreenBlockerEnable(false);

                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
                onExitStep();

            }

            yield return null;
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();

        }
    }
}