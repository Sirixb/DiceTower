using PlayFab.EconomyModels;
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
    public class CombatFTUEActivity : FTUEActivtyBase<CombatFTUEData>
    {
        [SerializeField] private RectTransform _swipeUpToolTip;
        [SerializeField] private RectTransform _doubleYourBetToolTip;

        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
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

        private async Task Intro()
        {
            OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

            await Task.Yield();

            Mediator.BackButtonEnable(false);
            Mediator.ScreenBlockerEnable(true);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
            {
                await OnNextStep();
            });
        }

        private async Task Second()
        {
            OnShowNextDialoge(MentorState.Happy, DialoguePosition.Center);

            //yield return null;
            Mediator.ScreenBlockerEnable(true);
        }

        private async Task ShowAskToSwipe()
        {
            _swipeUpToolTip.gameObject.SetActive(true);
            Mediator.ScreenBlockerEnable(false);

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.DialogueControl.Hide();

            while (true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    _swipeUpToolTip.gameObject.SetActive(false);

                    await OnNextStep();

                    break;
                }

                await Task.Yield();
            }
        }

        private async Task ShowBadStart()
        {
            ListenToEvent(GameEvent.OnDicePairingEnd, ShowBad);

            async Task ShowBad(object msg)
            {
                Mediator.ScreenBlockerEnable(true);
                OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    await OnNextStep();
                });

                UnlistenEvent(GameEvent.OnDicePairingEnd, ShowBad);
            }
        }

        private async Task ShowDoubleYourBet()
        {
            Mediator.ScreenBlockerEnable(false);
            Mediator.DialogueControl.Hide();

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            //--OnShowTooltip(4, new PositionConfig(), default);
            _doubleYourBetToolTip.gameObject.SetActive(true);

            while (true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Mediator.DialogueControl.Hide();
                    _doubleYourBetToolTip.gameObject.SetActive(false);

                    await OnNextStep();

                    break;
                }

                await Task.Yield();
            }
        }

        private async Task ShowOnWinBattle()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            ListenToEvent(GameEvent.OnCombatWin, async _ =>
            {
                OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom);
                Mediator.ScreenBlockerEnable(true);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    await OnNextStep();
                });
            });

            //--yield return null;
        }

        private async Task ShowWinBattleNextText()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            OnShowNextDialoge(MentorState.Happy, DialoguePosition.Bottom);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
            {
                await OnNextStep();
            });

            //--yield return null;
        }

        private async Task ShowWinBattleFinalText()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.DialogueControl.DialogueButton.onClick.AddListener(FinalTex);

            async void FinalTex()
            {
                Mediator.DialogueControl.Hide();
                Mediator.ScreenBlockerEnable(false);

                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
                await OnNextStep();
            }

            //yield return null;
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();

        }
    }
}