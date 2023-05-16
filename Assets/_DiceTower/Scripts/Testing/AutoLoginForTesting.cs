using CBS;
using CBS.Models;
using PlayFab;
using UnityEngine;

namespace DiceTower.Testing
{
    public class AutoLoginForTesting : MonoBehaviour
    {
#if UNITY_EDITOR
        public string mail = "test@test.com";
        public string password = "123456";
        private IAuth Auth { get; set; }

        void Start()
        {
            Auth = CBSModule.Get<CBSAuthModule>();
            if (!PlayFabSettings.staticPlayer.IsClientLoggedIn())
            {
                Login(mail, password);
            }
        }
        /// <summary>
        /// Automatically Logs in the user using the mail and password provided
        /// </summary>
        /// <param name="mail">The mail of the user</param>
        /// <param name="password">The password of the user</param>
        /// <returns>If the login was successful</returns>
        public void Login(string mail, string password)
        {
            var loginRequest = new CBSMailLoginRequest
            {
                Mail = mail,
                Password = password
            };
            Auth.LoginWithMailAndPassword(loginRequest, OnUserLogined);
        }
        /// <summary>
        /// Checks if the user successfully logged in
        /// </summary>
        /// <param name="result">The result of the login request</param>
        private void OnUserLogined(CBSLoginResult result)
        {
            if (result.IsSuccess)
            {
                Debug.Log("Successfully Login in");
            }
        }
#endif
    }
}