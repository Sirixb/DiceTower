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
        public override string Name => Consts.IDs.FTUE.BossStep;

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

                    cont = true;

                    await OnNextStep();
                });

                while (!cont)
                {
                    await Task.Yield();
                }
            }
        }

        private async Task ShowEndBossBattle()
        {
            if (gameObject.activeInHierarchy)
            {
                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                ListenToEvent(GameEvent.OnCombatWin, Act);

                async Task Act(object msg)
                {
                    UnlistenEvent(GameEvent.OnCombatWin, Act);

                    Mediator.ScreenBlockerEnable(true);

                    OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom);

                    var cont = false;

                    Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                    {
                        Mediator.ScreenBlockerEnable(false);
                        Mediator.DialogueControl.Hide();

                        cont = true;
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
