using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using CBS.Models;
using DiceTowerNew;
using Newtonsoft.Json;
using System;

public class PlayfabAnalytics : MonoBehaviour
{
    public static PlayfabAnalytics _instance;

    private AnalyticsObjects analyticsObjects = new AnalyticsObjects();
    public AnalyticsObjects _analyticsObjects { get { return analyticsObjects; } set { analyticsObjects = value; } }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
        }
        else
        {
            _instance = this;
        }
    }

    public void SendPlayerEvent(string eventName, Dictionary<string, object> infoData)
    {
        PlayFabClientAPI.WritePlayerEvent(new WriteClientPlayerEventRequest()
        {
            Body = infoData,
            EventName = eventName
        },
        OnEventWritten,
        errorCallback => Debug.LogError(errorCallback.GenerateErrorReport()));
    }

    public void SendPlayerEventUnified(string eventName, Dictionary<string, object> infoData)
    {
        Dictionary<string, object> auxInfoData = analyticsObjects.SetDataAndReturnObj(eventName, infoData);

        PlayFabClientAPI.WritePlayerEvent(new WriteClientPlayerEventRequest()
        {
            Body = auxInfoData,
            EventName = eventName
        },
        OnEventWritten,
        errorCallback => Debug.LogError(errorCallback.GenerateErrorReport()));
    }

    public void SendPlayerEventPartial(string eventName, Dictionary<string, object> infoData)
    {
        PlayFabClientAPI.WritePlayerEvent(new WriteClientPlayerEventRequest()
        {
            Body = infoData,
            EventName = eventName
        },
        OnEventWritten,
        errorCallback => Debug.LogError(errorCallback.GenerateErrorReport()));
    }

    /*public void SendPlayerEventWithParameters()
    {
        PlayFabClientAPI.WritePlayerEvent(new WriteClientPlayerEventRequest()
        {
            Body = new Dictionary<string, object>() {
            { "ChestType", "chest_001" },
            { "LevelId", 7 }
        },
            EventName = "player_chest_opened"
        },
        OnEventWritten,
        errorCallback => Debug.LogError(errorCallback.GenerateErrorReport()));
    }*/

    /*public void SendPlayerCustomEvent(string eventName)
    {
        PlayFabClientAPI.WritePlayerEvent(new WriteClientPlayerEventRequest()
        {
            EventName = eventName
        },
        result => Debug.Log("Sent!"),
        errorCallback => Debug.LogError(errorCallback.GenerateErrorReport()));
    }*/

    public void OnEventWritten(WriteEventResponse response)
    {
        Debug.Log("Event " + response.ToJson() + " Written!");
        //Debug.Log("Event " + response.EventId + " Written!");
        //eventCounter++;
        //Debug.Log($"Event Written {eventCounter}".ToColor(HtmlColor.Olive));
    }



    /*public void SendAnalyticsData()
    {
        UpdateUserDataRequest request = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string>
            {
                {"tutorialTest_1", "on"},
                {"tutorialTest_2", "off"}
            }
        };

        PlayFabClientAPI.UpdateUserData(request, RequestResult, ErrorResult);*/

        /*GetTitleDataRequest request = new GetTitleDataRequest
        {
            Keys = new List<string>() { "TestUserData" }
        };

        PlayFabClientAPI.GetTitleData(request, RequestResult, ErrorResult);*/
        /*PlayFabClientAPI.GetTitleData(request, dataResult => {}, error => {});*/
    //}

    //private void RequestResult(GetTitleDataResult dataResult)
    private void RequestResult(UpdateUserDataResult dataResult)
    {
        //Debug.Log(dataResult.Data["TestUserData"]);
    }

    private void ErrorResult(PlayFabError error)
    {

    }

    #region Update Analytics:
    void OnApplicationQuit()
    {
        Debug.Log("Exit Game 01");
        SendPlayerEventPartial(Consts.IDs.Analytics.AppOpen, new Dictionary<string, object>()
            {
                { "time_open_play", Time.realtimeSinceStartup }
            });

        Debug.Log("Exit Game 02");
    }

    public void UpdateTotalOpenGame()
    {
        // Get the auxiliar by player prefs
        var auxTotalOpenGame = JsonConvert.DeserializeObject<KeyValuePair<string, int>>(
            PlayerPrefs.GetString("total_open_game",
            JsonConvert.SerializeObject(new KeyValuePair<string, int>())));

        // Get the current date that will be used as a key
        var auxShortDate = DateTime.UtcNow.ToShortDateString();

        // If the key is different from the current date, it means that it is a new day, so the value is reset
        if (!auxTotalOpenGame.Key?.Equals(auxShortDate) ?? true)
        {
            auxTotalOpenGame = new KeyValuePair<string, int>(auxShortDate, 0);
        }

        // Modify the key value pair adding 1 to the value
        auxTotalOpenGame = new KeyValuePair<string, int>(auxTotalOpenGame.Key, auxTotalOpenGame.Value + 1);

        // Save the auxiliar by player prefs
        PlayerPrefs.SetString("total_open_game", JsonConvert.SerializeObject(auxTotalOpenGame));

        // Send the analytics
        SendPlayerEventUnified(
            Consts.IDs.Analytics.AppOpen,
            new Dictionary<string, object>()
            {
                { "total_open_game", auxTotalOpenGame },
            });
    }
    #endregion
}
