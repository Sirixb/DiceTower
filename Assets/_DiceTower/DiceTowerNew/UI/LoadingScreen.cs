using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class LoadingScreen : MonoBehaviour
    {
        public void Hide()
        {
            StartCoroutine(Wait());

            IEnumerator Wait()
            {
                PlayfabAnalytics._instance.SendPlayerEventUnified(Consts.IDs.Analytics.FTUEStep, new Dictionary<string, object>()
                {
                   { "step_number", 1 },
                   { "step_name", "game_loading_step" },
                   { "is_final_step", true },
                   { "step_duration", Time.realtimeSinceStartup }
                });


                yield return new WaitForSeconds(1);

                
                Destroy(gameObject);
            }
          
        }
    }
}
