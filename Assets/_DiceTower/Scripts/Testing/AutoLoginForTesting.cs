using System.Collections;
using System.Collections.Generic;
using CBS;
using PlayFab;
using UnityEngine;
using UnityEngine.Serialization;

public class AutoLoginForTesting : MonoBehaviour
{
#if UNITY_EDITOR
    public string mail = "test@test.com";
    public string password = "123456";
    private IAuth Auth { get; set; }

    void Start()
    {
        Auth = CBSModule.Get<CBSAuth>();
        if (!PlayFabSettings.staticPlayer.IsClientLoggedIn())
        {
            Login(mail, password);
        }
    }

    public void Login(string mail, string password)
    {
        var loginRequest = new CBSMailLoginRequest
        {
            Mail = mail,
            Password = password
        };
        Auth.LoginWithMailAndPassword(loginRequest, OnUserLogined);
    }

    private void OnUserLogined(CBSLoginResult result)
    {
        if (result.IsSuccess)
        {
            Debug.Log("Successfully Login in");
        }
    }
#endif
}