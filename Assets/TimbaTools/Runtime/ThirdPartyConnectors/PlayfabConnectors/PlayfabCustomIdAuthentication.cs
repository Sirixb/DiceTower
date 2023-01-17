using PlayFab;
using PlayFab.ClientModels;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.Backend {
    public class PlayfabCustomIdAuthentication : MonoBehaviour, IAuthentication {
        /// <summary>
        /// If set to true. SystemInfo.deviceUniqueIdentifier will be used instead of the customId defined in the inspector. 
        /// </summary>
        public bool useUniqueDeviceIdentifier;

        /// <summary>
        /// Any string you want to use to create the playfab player. 
        /// Setting it in the inspector is useful when you need to create multiple players manually for quick testing in the editor
        /// If useUniqueDeviceIdentifier is set to true this value will be overriten
        /// </summary>
        public string customId;

        public string PlayerId { get; private set; }

        private void Awake() {
            if (useUniqueDeviceIdentifier) {
                customId = SystemInfo.deviceUniqueIdentifier;
            }
            PlayerId = null;
            Login();
        }

        public void Login() {
            var request = new LoginWithCustomIDRequest { CustomId = customId, CreateAccount = true };
            PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
        }

        public void Logout() {
            throw new System.NotImplementedException();
        }

        private void OnLoginSuccess(LoginResult result) {
            Debug.LogFormat("Playfab LoginWithCustomID successful {0}", result.ToJson());
            PlayerId = result.PlayFabId; 
        }

        private void OnLoginFailure(PlayFabError error) {
            Debug.LogErrorFormat("Playfab LoginWithCustomID failed:\n{0}", error.GenerateErrorReport());
        }

        public bool IsReady() {
            return PlayerId != null;
        }
    }
}
