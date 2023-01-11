using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.Backend {
    public class DummyAuthentication : MonoBehaviour, IAuthentication {
        public string customId;
        public string PlayerId { get; private set; }

        private void Awake() {
            PlayerId = customId;
        }

        public void Login() {
        }

        public void Logout() {
            throw new System.NotImplementedException();
        }

         public bool IsReady() {
            return PlayerId != null;
        }
    }
}
