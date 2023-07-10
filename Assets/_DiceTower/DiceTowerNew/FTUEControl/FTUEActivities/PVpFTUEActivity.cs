using CBS.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVpFTUEActivity : FTUEActivtyBase<PVPFTUEData>
    {
        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                ShowClickStealButton,
                ShowStealCaught
            };
        }


        private async Task Intro()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            Mediator.ScreenBlockerEnable(true);

            await Task.Delay(1300);
            Debug.Log("Enter PVP tutorial");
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

            while (!cont)
            {
                await Task.Yield();
            }

        }

        private async Task ShowClickStealButton()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            await Task.Delay(700);
            Mediator.ShowHandCursor(new Vector2(-79, -744));
            var cont = false;

            ListenToEvent(GameEvent.OnPVpPlayerIntentions, async msg =>
            {
                var intentions = (PVPPlayerDecision)msg;

                Mediator.HideHandCursor();

                if (intentions == PVPPlayerDecision.Steal)
                {
                    Mediator.ScreenBlockerEnable(true);

                    await Task.Delay(700);

                    OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center, new Vector2(0, 100));
                    Mediator.DialogueControl.DialogueButton.onClick.AddListener(OnClose);

                    void OnClose()
                    {
                        Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                        cont = true;
                        Mediator.DialogueControl.Hide();
                        Mediator.ScreenBlockerEnable(false);

                    }

                }
                else
                {
                    Debug.LogError("Wrong tutorial election, fix");
                }
            });

            while (!cont)
            {
                await Task.Yield();
            }

            await OnNextStep();
        }

        private async Task ShowStealCaught()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();


            ListenToEvent(GameEvent.OnStealResult, async msg => 
            {
                var stealResult = (PVPStealResultType)msg;

                if(stealResult == PVPStealResultType.FailAndFight)
                {
                    OnShowNextDialoge(MentorState.Severe, DialoguePosition.Bottom);
                }
            });

           
            while (true)
            {
                await Task.Yield();
            }
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();


        }

    }
}
