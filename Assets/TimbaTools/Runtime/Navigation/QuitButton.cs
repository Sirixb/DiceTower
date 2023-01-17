using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using UnityEngine;

namespace Timba.SceneNavigation {
    public class QuitButton : MonoBehaviour {
        private INavigation navigation;
        
        private void Awake() {
            navigation = ServiceLocator.Instance.GetService<INavigation>();
        }

        public void Quit() {
            navigation.Quit();
        }
    }
}
