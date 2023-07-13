using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using CBS.Models;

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
    /*void OnApplicationQuit()
    {
        Debug.Log("Exit Game 01");
        SendPlayerEventUnified("app_open", new Dictionary<string, object>()
            {
                { "time_open_play", Time.realtimeSinceStartup }
            });

        Debug.Log("Exit Game 02");
    }*/
    #endregion
}
