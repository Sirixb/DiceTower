using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using UnityEngine;

namespace Timba.SceneNavigation {
    public class GotoButton : MonoBehaviour {
        private INavigation navigation;
        public string sceneAddress;

        private void Awake() {
            navigation = ServiceLocator.Instance.GetService<INavigation>();
        }

        public void GotoAddress() {
            navigation.GoTo(sceneAddress);
        }
    }
}
