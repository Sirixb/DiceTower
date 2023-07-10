using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVpFTUEActivity : FTUEActivtyBase<PVPFTUEData>
    {
        protected override void Config(out Func<Action, IEnumerator>[] steps)
        {
            steps = new Func<Action, IEnumerator>[]
            {
                Intro,
            };
        }

        private IEnumerator Intro(Action onExitStep)
        {
            Debug.Log("Enter PVP tutorial");
            
            //Time.timeScale = 0;
            OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Center);

            yield return null;
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();


        }

    }
}
