using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.Boot {
    public class SkippableBootingSequenceItem : MonoBehaviour
    {
        public float duration;

        IEnumerator Start() {
    #if UNITY_ANDROID
		    QualitySettings.vSyncCount = 1;
		    // Application.targetFrameRate = 60;
    #endif
            float elapsedTime = 0;
            while (elapsedTime < duration) {
                if (Input.anyKey) {
                    break;
                }
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            FindObjectOfType<BootingSequence>().LoadNextScene();
        }
    }
}
