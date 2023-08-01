using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class BossFTUEActivity : FTUEActivtyBase<BossFTUEData>
    {
        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                Intro2,
                Intro3,
                Intro4,
                ShowEndBossBattle
            };
        }

        private async Task Intro()
        {
            OnStartRecordStep();

            if (gameObject.activeInHierarchy)
            {
                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                Mediator.ScreenBlockerEnable(true);

                OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);

                var cont = false;

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(A);

                async void A()
                {
                    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                    Mediator.ScreenBlockerEnable(false);
                    Mediator.DialogueControl.Hide();
                    OnPlayfabSendStep(Consts.IDs.FTUE.BossSteps.Intro);

                    cont = true;

                    await OnNextStep();
                }

                while (!cont)
                {
                    await Task.Yield();
                }
            }
        }


        public async Task Intro2()
        {
            OnStartRecordStep();

            DiceSlider diceSlider = FindObjectsOfType<DiceSlider>(true).Where(a=>a.gameObject.name == "Dice_Slider_Boss").First();

            while (!diceSlider.gameObject.activeInHierarchy)
            {
                await Task.Yield();
            }

            while (diceSlider.gameObject.activeInHierarchy)
            {
                await Task.Yield();
            }

            Time.timeScale = 0;
            if (gameObject.activeInHierarchy)
            {

                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                Mediator.ScreenBlockerEnable(true);

                OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);

                var cont = false;

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(A);

                async void A()
                {
                    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                    Mediator.ScreenBlockerEnable(false);
                    Mediator.DialogueControl.Hide();
                    OnPlayfabSendStep(Consts.IDs.FTUE.BossSteps.Intro);

                    cont = true;

                    await OnNextStep();
                }

                while (!cont)
                {
                    await Task.Yield();
                }
            }
            
        }

        private async Task Intro3()
        {
            OnStartRecordStep();

            if (gameObject.activeInHierarchy)
            {
                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                Mediator.ScreenBlockerEnable(true);

                OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);

                var cont = false;

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(A);

                async void A()
                {
                    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                    Mediator.ScreenBlockerEnable(false);
                    Mediator.DialogueControl.Hide();
                    OnPlayfabSendStep(Consts.IDs.FTUE.BossSteps.Intro);

                    cont = true;

                    await OnNextStep();
                }

                while (!cont)
                {
                    await Task.Yield();
                }
            }
        }

        private async Task Intro4()
        {
            OnStartRecordStep();

            if (gameObject.activeInHierarchy)
            {
                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                Mediator.ScreenBlockerEnable(true);

                OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);

                var cont = false;

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    Mediator.ScreenBlockerEnable(false);
                    Mediator.DialogueControl.Hide();
                    OnPlayfabSendStep(Consts.IDs.FTUE.BossSteps.Intro);

                    cont = true;

                    await OnNextStep();
                });

                while (!cont)
                {
                    await Task.Yield();
                }

                Time.timeScale = 1;
            }
        }

        private async Task ShowEndBossBattle()
        {
            OnStartRecordStep();

            if (gameObject.activeInHierarchy)
            {
                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                ListenToEvent(GameEvent.OnBossCombatWin, Act);

                async Task Act(object msg)
                {
                    UnlistenEvent(GameEvent.OnBossCombatWin, Act);

                    //await Task.Delay(3000);

                    Mediator.ScreenBlockerEnable(true);

                    OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom);
                    OnPlayfabSendStep(Consts.IDs.FTUE.BossSteps.BossDefeat);
                    OnStartRecordStep();

                    Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                    {
                        OnPlayfabSendStep(Consts.IDs.FTUE.BossSteps.OnExit);

                        Mediator.ScreenBlockerEnable(false);
                        Mediator.DialogueControl.Hide();

                        await OnNextStep();
                    });
                }
            }
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();
        }
    }
}
