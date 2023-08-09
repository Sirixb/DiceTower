using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

using System.Collections;
using System.Collections.Generic;
using DiceTowerNew;

public class PlayfabManager : MonoBehaviour
{
    [SerializeField] private DiceTowerNew.LoadingScreen _loadingScreen;

    public void Start()
    {
        /*if (string.IsNullOrEmpty(PlayFabSettings.staticSettings.TitleId))
        {
            
            //Please change the titleId below to your own titleId from PlayFab Game Manager.
            //If you have already set the value in the Editor Extensions, this can be skipped.
            
            PlayFabSettings.staticSettings.TitleId = "42";
        }*/

        //RunLoginUnityEditor();

#if UNITY_ANDROID && !UNITY_EDITOR //Pragmas
        RunLoginAndroid();
#elif UNITY_IPHONE && !UNITY_EDITOR //UNITY_IOS
        RunLoginIOS();
#else
        RunLoginUnityEditor();
#endif
    }

    #region LOGIN:
    private void RunLoginAndroid()
    {
        Debug.Log("Android Login");

        LoginWithAndroidDeviceIDRequest androidRequest = new LoginWithAndroidDeviceIDRequest
        {
            AndroidDeviceId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithAndroidDeviceID(androidRequest, OnLoginSuccess, OnLoginFailure);
    }

    private void RunLoginIOS()
    {
        Debug.Log("iOS Login");

        LoginWithIOSDeviceIDRequest iosRequest = new LoginWithIOSDeviceIDRequest
        {
            DeviceId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithIOSDeviceID(iosRequest, OnLoginSuccess, OnLoginFailure);
    }

    private void RunLoginUnityEditor()
    {
        Debug.Log("Editor Login");

        var request = new LoginWithCustomIDRequest { CustomId = SystemInfo.deviceUniqueIdentifier, CreateAccount = true };
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        bool auxIsFirstOpen = false;

        PlayerPrefs.SetString(Consts.IDs.Analytics.PlayerPrefs.PlayerID, result.PlayFabId);

        if (result.NewlyCreated)
        {
            Debug.Log("Create account");
            PlayfabAnalytics._instance._analyticsObjects._app_open["is_first_open"] = true;
            auxIsFirstOpen = true;
        }

        PlayfabAnalytics._instance._analyticsObjects._app_open["loading_duration"] = Time.realtimeSinceStartup;
        //PlayfabAnalytics._instance.SendPlayerEvent("app_open", PlayfabAnalytics._instance._analyticsObjects._app_open);

        //Debug.Log("Time.realtimeSinceStartup: " + Time.realtimeSinceStartup);

        //PlayfabAnalytics._instance.SendPlayerEventUnified("app_open", new Dictionary<string, object>()
        //    {
        //        { "is_first_open", auxIsFirstOpen },
        //        { "loading_duration", Time.realtimeSinceStartup }
        //    });

        //PlayfabAnalytics._instance.SendPlayerEventPartial("app_open", new Dictionary<string, object>()
        //    {
        //        { "is_first_open", auxIsFirstOpen },
        //        { "loading_duration", Time.realtimeSinceStartup }
        //    });

        //PlayfabAnalytics._instance.SendAnalyticsData();

        //PlayfabAnalytics._instance._analyticsObjects._app_open["is_first_open"] = true;
        //PlayfabAnalytics._instance.SendPlayerEvent("app_open", PlayfabAnalytics._instance._analyticsObjects._app_open);
        StartCoroutine(WaitUntilClientIsLogged());

        Debug.Log("Is LOGIN!");

        IEnumerator WaitUntilClientIsLogged()
        {
            yield return new WaitUntil(PlayFabClientAPI.IsClientLoggedIn);
            PlayfabAnalytics._instance.UpdateTotalOpenGame();
            _loadingScreen.Hide();
        }
    }

    private void OnLoginFailure(PlayFabError error)
    {
        Debug.LogWarning("Something went wrong with your first API call.  :(");
        Debug.LogError("Here's some debug information:");
        Debug.LogError(error.GenerateErrorReport());
    }
    #endregion
}