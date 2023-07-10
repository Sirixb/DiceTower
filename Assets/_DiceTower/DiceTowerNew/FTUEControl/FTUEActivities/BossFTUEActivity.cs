using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public class BossFTUEActivity : FTUEActivtyBase<BossFTUEData>
    {
        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                ShowEndBossBattle
            };
        }


        private async Task Intro()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            Mediator.ScreenBlockerEnable(true);

            //Time.timeScale = 0;
            OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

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

        private async Task ShowEndBossBattle()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            ListenToEvent(GameEvent.OnCombatWin, async _ =>
            {
                Mediator.ScreenBlockerEnable(true);

                //Time.timeScale = 0;
                OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom);

                var cont = false;

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    Mediator.ScreenBlockerEnable(false);
                    Mediator.DialogueControl.Hide();

                    cont = true;

                    await OnNextStep();
                });
            });
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();
        }
    }
}
