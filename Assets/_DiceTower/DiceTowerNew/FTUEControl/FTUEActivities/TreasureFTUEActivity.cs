using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class TreasureFTUEActivity : FTUEActivtyBase<TreasureFTUEData>
    {
        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro
            };
        }

        private async Task Intro()
        {
            Debug.Log("Start treasure activity");

            OnStartRecordStep();
            OnPlayfabSendStep(Consts.IDs.FTUE.TreasureSteps.Intro);

            OnStartRecordStep();

            ListenToEvent(GameEvent.OnTreasureRoomExit, async _ => 
            {
                OnPlayfabSendStep(Consts.IDs.FTUE.TreasureSteps.OnExit);

                await OnNextStep();
            });
        }
    }
}
