using CBS;
using CBS.Core.Auth;
using CBS.Models;
using CBS.Scriptable;
using CBS.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceTower.LoginScripts
{
    public class LoginController : MonoBehaviour
    {
        private AuthPrefabs AuthUIData { get; set; }

        [SerializeField] private LoginUI LoginForm;
        
        
        //[SerializeField] private LoginForm LoginForm;
        private AuthData AuthData { get; set; }
        private IAuth Auth { get; set; }

        void Start()
        {
            ShowLoginScreen();
            AutoLogin();
        }

        ///<summary>
        /// Shows the LoginScreen with an OnLoginComplete event to check if the login was successful.
        ///</summary>
        ///<param name="result">The result of the login.</param>
        ///<param name="mail">The mail of the user.</param>
        ///<param name="password">The password of the user.</param>
        private void ShowLoginScreen()
        {
            // subscribe to success login
            LoginForm.Initialize();
            LoginForm.OnLogined += OnLoginComplete;
        }
        private void OnLoginComplete(CBSLoginResult result, string mail, string password)
        {
            if (result.IsSuccess)
            {
                if (LoginForm != null)
                {
                    LoginForm.OnLogined -= OnLoginComplete;
                }

                SaveUserInfo(mail, password);
                SceneManager.LoadScene(1);
            }
        }
        ///<summary>
        /// AutoLogins the user if the mail and password are saved in the PlayerPrefs.
        ///</summary>
        private void AutoLogin()
        {
            string mail = PlayerPrefs.GetString("mail");
            string password = PlayerPrefs.GetString("password");
            if (!string.IsNullOrEmpty(mail) && !string.IsNullOrEmpty(password))
            {
                LoginForm.Login(mail, password);
            }
        }
        ///<summary>
        /// Saves the user's mail and password in the PlayerPrefs.
        ///</summary>
        ///<param name="mail">The mail of the user.</param>
        ///<param name="password">The password of the user.</param>
        private void SaveUserInfo(string mail, string password)
        {
            PlayerPrefs.SetString("mail", mail);
            PlayerPrefs.SetString("password", password);
        }
    }
}