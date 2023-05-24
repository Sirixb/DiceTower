using System;
using CBS;
using CBS.Models;
using CBS.UI;
using CBS.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTower.LoginScripts
{
    public class LoginUI : MonoBehaviour
    {
        [SerializeField] private InputField MailInput;
        [SerializeField] private InputField PasswordInput;
        [SerializeField] private InputField CustomIDInput;

        public event Action<CBSLoginResult, string, string> OnLogined;

        private IAuth Auth { get; set; }

        private string _mail;
        private string _password;

        private void OnDisable()
        {
            Clear();
        }
        /// <summary>
        /// Initializes the LoginUI.
        /// </summary>
        public void Initialize()
        {
            Auth = CBSModule.Get<CBSAuthModule>();
        }
        /// <summary>
        /// Logs in with provided mail and password credentials.
        /// </summary>
        /// <param name="mail">The user's mail address.</param>
        /// <param name="password">The user's password.</param>
        public void Login(string mail, string password)
        {
            this._mail = mail;
            this._password = password;
            var loginRequest = new CBSMailLoginRequest
            {
                Mail = mail,
                Password = password
            };
            new PopupViewer().ShowLoadingPopup();
            Auth.LoginWithMailAndPassword(loginRequest, OnUserLogined);
        }

        /// <summary>
        /// Logs in with provided mail and password credentials.
        /// </summary>
        public void OnLoginWithMail()
        {
            if (InputValid())
            {
                // get credentials
                _mail = MailInput.text;
                _password = PasswordInput.text;
                // start login
                var loginRequest = new CBSMailLoginRequest
                {
                    Mail = _mail,
                    Password = _password
                };
                // login request
                new PopupViewer().ShowLoadingPopup();
                Auth.LoginWithMailAndPassword(loginRequest, OnUserLogined);
            }
            else
            {
                // show error message
                new PopupViewer().ShowSimplePopup(new PopupRequest
                {
                    Title = AuthTXTHandler.ErrorTitle,
                    Body = AuthTXTHandler.InvalidInput
                });
            }
        }
        /// <summary>
        /// Logs in with device ID.
        /// </summary>
        public void OnLoginWithdeviceID()
        {
            new PopupViewer().ShowLoadingPopup();
            Auth.LoginWithDevice(OnUserLogined);
        }
        /// <summary>
        /// Logs in with custom ID.
        /// </summary>
        public void OnLoginWithCustomID()
        {
            string customID = CustomIDInput.text;
            if (!string.IsNullOrEmpty(customID))
            {
                new PopupViewer().ShowLoadingPopup();
                Auth.LoginWithCustomID(customID, OnUserLogined);
            }
        }
        /// <summary>
        /// Callback for user login.
        /// </summary>
        /// <param name="result">The login result.</param>
        private void OnUserLogined(CBSLoginResult result)
        {
            new PopupViewer().HideLoadingPopup();
            if (result.IsSuccess)
            {
                // goto main screen
                OnLogined?.Invoke(result, _mail, _password);
                gameObject.SetActive(false);
            }
            else
            {
                // show error message
                new PopupViewer().ShowFabError(result.Error);
            }
        }
        /// <summary>
        /// Checks if a subscription to login is active.
        /// </summary>
        /// <returns>bool</returns>
        public bool IsSubscribeToLogin()
        {
            return OnLogined.GetInvocationList().Length != 0;
        }
    
        /// <summary>
        /// Checks if inputs in LoginUI are valid.
        /// </summary>
        /// <returns>bool</returns>
        private bool InputValid()
        {
            bool mailValid = !string.IsNullOrEmpty(MailInput.text);
            bool passwordValid = !string.IsNullOrEmpty(PasswordInput.text);
            return mailValid && passwordValid;
        }

        /// <summary>
        /// Resets LoginUI view.
        /// </summary>
        private void Clear()
        {
            MailInput.text = string.Empty;
            PasswordInput.text = string.Empty;
            _mail = string.Empty;
            _password = string.Empty;
        }
        /// <summary>
        /// Hides the LoginUI gameobject.
        /// </summary>
        private void HideWindow()
        {
            gameObject.SetActive(false);
        }
    }
}