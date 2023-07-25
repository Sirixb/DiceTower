using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public class HiddenLevelFTUEActivity : FTUEActivtyBase<RandomEncounterFTUEData>
    {
        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
            };
        }


        private async Task Intro()
        {
            OnPlayfabSendStep(Consts.IDs.FTUE.HiddenSteps.Intro);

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

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();
        }
    }
}
