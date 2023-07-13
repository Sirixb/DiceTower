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
        public override string Name => Consts.IDs.FTUE.TreasureStepName;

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

            ListenToEvent(GameEvent.OnTreasureRoomExit, async _ => 
            {
                await OnNextStep();
            });
        }
    }
}
