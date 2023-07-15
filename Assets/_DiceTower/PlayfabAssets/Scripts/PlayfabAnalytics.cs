using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using CBS.Models;
using DiceTowerNew;
using Newtonsoft.Json;
using System;
using System.Linq;
using DiceTowerNew.Analytics;

public class PlayfabAnalytics : MonoBehaviour
{
    public static PlayfabAnalytics _instance;

    private AnalyticsObjects analyticsObjects = new AnalyticsObjects();
    public AnalyticsObjects _analyticsObjects { get { return analyticsObjects; } set { analyticsObjects = value; } }

    private Queue<PlayFabEvent> playFabEvents = new ();

    private bool isAvailableToSend = true;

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
        playFabEvents.Enqueue(new PlayFabEvent(eventName, infoData));

        TryToSendEvent();
    }

    public void SendPlayerEventUnified(string eventName, Dictionary<string, object> infoData)
    {
        Dictionary<string, object> auxInfoData = analyticsObjects.SetDataAndReturnObj(eventName, infoData);

        playFabEvents.Enqueue(new PlayFabEvent(eventName, auxInfoData));

        TryToSendEvent();
    }

    public void SendPlayerEventPartial(string eventName, Dictionary<string, object> infoData)
    {
        playFabEvents.Enqueue(new PlayFabEvent(eventName, infoData));

        TryToSendEvent();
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

    private void TryToSendEvent()
    {
        if (playFabEvents.Count > 0 && isAvailableToSend)
        {
            isAvailableToSend = false;
            SendEvent();
        }
    }

    private void SendEvent()
    {
        PlayFabEvent auxPlayFabEvent = playFabEvents.Dequeue();

        PlayFabClientAPI.WritePlayerEvent(new WriteClientPlayerEventRequest()
        {
            Body = auxPlayFabEvent.infoData,
            EventName = auxPlayFabEvent.eventID
        },
        OnEventWritten,
        errorCallback => Debug.LogError(errorCallback.GenerateErrorReport()));
    }

    private void OnEventWritten(WriteEventResponse response)
    {
        Debug.Log($"<color=green>Event Written!</color>\n\n <color=cyan>{JsonConvert.SerializeObject(response, Formatting.Indented)}</color>");
        //Debug.Log("Event " + response.ToJson() + " Written!");
        //eventCounter++;
        //Debug.Log($"Event Written {eventCounter}".ToColor(HtmlColor.Olive));

        ////.........
        ///

        isAvailableToSend = true;
        TryToSendEvent();

        //isAvailableToSend = true;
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

    public void UpdateCommodity(CommodityID commonityID, TransactionType transactionType, IRoomBase roomController, int quantity, int startBalance, bool isTransactionStacking = true)
    {
        var auxCommodityID = commonityID switch
        {
            CommodityID.Coin => Consts.IDs.Analytics.Commodity.Coin,
            CommodityID.Key => Consts.IDs.Analytics.Commodity.Key,
            CommodityID.Equipment => Consts.IDs.Analytics.Commodity.Equipment,
            CommodityID.None or _ => "None",
        };

        var auxTransactionType = transactionType switch
        {
            TransactionType.Buy => Consts.IDs.Analytics.TransactionType.Buy,
            TransactionType.Spend => Consts.IDs.Analytics.TransactionType.Spend,
            TransactionType.Receive => Consts.IDs.Analytics.TransactionType.Receive,
            TransactionType.None or _=> "None",
        };
        var auxQuantity = (transactionType == TransactionType.Receive ? quantity : -quantity);
        var auxStartKeyBalance = startBalance;
        var auxEndKeyBalance = auxStartKeyBalance + auxQuantity;

        var auxRoomType = roomController switch
        {
            CombatRoomController => "combat",
            NPCRoomController => "npc",
            PVPRoomController => "pvp",
            BossRoomController => "boss",
            TreasureRoomController => "treasure",
            _ => "room",
        };

        var auxReferenceID = $"{auxRoomType}_room";
        var auxReferenceName = $"{roomController.GetType().Name} Room";

        // Get the auxiliar by player prefs
        var auxTransactionID = PlayerPrefs.GetString(Consts.IDs.Analytics.PlayerPrefs.Transaction, "transaction_0");

        // Only if the transaction is stacking, the transaction id is increased
        if (isTransactionStacking)
        { 
            var auxTransactionIDSplitedArray = auxTransactionID.Split('_').ToList();

            auxTransactionIDSplitedArray[1] = (int.Parse(auxTransactionIDSplitedArray[1]) + 1).ToString();
            auxTransactionIDSplitedArray.Insert(1, "_");

            auxTransactionID = string.Concat(auxTransactionIDSplitedArray);
            PlayerPrefs.SetString(Consts.IDs.Analytics.PlayerPrefs.Transaction, auxTransactionID);
        }

        // Send the analytics
        _instance.SendPlayerEventUnified(
            Consts.IDs.Analytics.CommodityTransaction,
            new Dictionary<string, object>()
            {
                { "commodity_id", auxCommodityID },
                { "transaction_id", auxTransactionID },
                { "transaction_type", auxTransactionType },
                { "quantity", auxQuantity },
                { "start_balance", auxStartKeyBalance },
                { "end_balance", auxEndKeyBalance },
                { "reference_id", auxReferenceID },
                { "reference_name", auxReferenceName },
            });
    }
    #endregion
}


public class PlayFabEvent
{
    public string eventID { get; }

    public Dictionary<string, object> infoData { get; }

    public PlayFabEvent(string locEventID, Dictionary<string, object> locInfoData)
    {
        eventID = locEventID;
        infoData = locInfoData;
    }
}