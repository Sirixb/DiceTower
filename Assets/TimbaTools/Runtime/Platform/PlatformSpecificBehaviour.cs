using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.Platforms {
    public class PlatformSpecificBehaviour : MonoBehaviour {
        public Platform platform;

        private void Awake() {
            if(BuildSettingsManager.GetInstance.GetSettings.platform != platform) {
                Destroy(this.gameObject);
            }
        }
    }
}
