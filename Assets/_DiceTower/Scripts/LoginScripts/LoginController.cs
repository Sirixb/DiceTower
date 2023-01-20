using CBS;
using CBS.Core.Auth;
using CBS.Scriptable;
using CBS.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _DiceTower.Scripts.LoginScripts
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

        private void AutoLogin()
        {
            string mail = PlayerPrefs.GetString("mail");
            string password = PlayerPrefs.GetString("password");
            if (!string.IsNullOrEmpty(mail) && !string.IsNullOrEmpty(password))
            {
                LoginForm.Login(mail, password);
            }
        }

        private void SaveUserInfo(string mail, string password)
        {
            PlayerPrefs.SetString("mail", mail);
            PlayerPrefs.SetString("password", password);
        }
    }
}