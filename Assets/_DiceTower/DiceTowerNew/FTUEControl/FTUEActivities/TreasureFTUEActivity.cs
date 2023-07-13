using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public class TreasureFTUEActivity : FTUEActivtyBase<BossFTUEData>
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
            ListenToEvent(GameEvent.OnTreasureRoomExit, async _ => 
            {
                await OnNextStep();
            });
        }
    }
}
