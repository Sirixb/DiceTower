using DiceTowerNew;
using DiceTowerNew.Analytics;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using HeroType = DiceTowerNew.HeroType;
using Outcome = DiceTowerNew.Outcome;
using OutcomeType = DiceTowerNew.OutcomeType;
using PlayerPrefs = UnityEngine.PlayerPrefs;
using TransactionType = DiceTowerNew.Analytics.TransactionType;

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
        _response => OnEventWritten(_response, auxPlayFabEvent.eventID),
        errorCallback => Debug.LogError(errorCallback.GenerateErrorReport()));
    }

    private void OnEventWritten(WriteEventResponse response, string eventID)
    {
        Debug.Log($"<color=cyan>Analytic Event Registered: <b>{eventID}</b></color>\n\n <color=magenta>{JsonConvert.SerializeObject(response, Formatting.Indented)}</color>");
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

    public void UpdateCommodity(CommodityID commonityID, TransactionType transactionType, int quantity, (string id, string name) reference, bool isTransactionStacking = true, int? startBalance = null, int? endBalance = null)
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
        var auxStartKeyBalance = startBalance ?? (endBalance.HasValue ? endBalance.Value - auxQuantity : 0);
        var auxEndKeyBalance = endBalance ?? auxStartKeyBalance + auxQuantity;
        var auxReferenceID = reference.id;
        var auxReferenceName = reference.name;

        // Get the auxiliar by player prefs
        var transactionCount = PlayerPrefs.GetInt(Consts.IDs.Analytics.PlayerPrefs.Transaction, 0);

        // Get the player id
        var playerID = PlayerPrefs.GetString(Consts.IDs.Analytics.PlayerPrefs.PlayerID);

        // Only if the transaction is stacking, the transaction id is increased
        if (isTransactionStacking)
        {
            // Increase transaction count
            transactionCount += 1;
            PlayerPrefs.SetInt(Consts.IDs.Analytics.PlayerPrefs.Transaction, transactionCount);
        }

        // Join the transaction id with the transaction count
        var auxTransactionID = $"T{transactionCount}";

        // Concatenate the transaction id with the player id
        auxTransactionID = string.Concat(new string[] { auxTransactionID, "_", playerID, });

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
    
    public void UpdateRunStarted(string runID, int runStartingLife, int currentCoins, TowerFloorInfo[] towerRooms, HeroType heroType, PlayerEquipment heroStartEquipment)
    {
        var auxRunID = runID;
        var auxStartingLives = runStartingLife;
        var auxPlayerBalance = new { keys = PlayerPrefs.GetInt("Keys", 0), coins = currentCoins };
        var auxTowerType = PlayerPrefs.GetInt("Dungeon", 0) switch
        {
            0 => Consts.IDs.Analytics.TowerType.Garden,
            1 => Consts.IDs.Analytics.TowerType.Ice,
            2 => Consts.IDs.Analytics.TowerType.RockAndFire,
            _ => throw new NotImplementedException(),
        };
        var auxTowerRooms = towerRooms?.ToDictionary(
            x => $"floor_{Array.IndexOf(towerRooms, x)}", 
            x => x.RoomTypes.Select(x => x.ToString()).ToArray());

        var auxHeroType = heroType switch
        {
            HeroType.Warrior => Consts.IDs.Analytics.HeroType.Warrior,
            HeroType.Wizard => Consts.IDs.Analytics.HeroType.Wizard,
            HeroType.Thief => Consts.IDs.Analytics.HeroType.Thief,
            _ => "None",
        };
        var auxHeroStartEquipment = heroStartEquipment
            ?.GetAllEquipment()
            ?.ToDictionary(x => x.Key, x => x.Value.Name);

        // Send the analytics
        _instance.SendPlayerEventUnified(
            Consts.IDs.Analytics.RunStarted,
            new Dictionary<string, object>()
            {
                { "run_id", auxRunID },
                { "tower_id", auxTowerType },
                { "run_start_lives", auxStartingLives },
                { "run_player_start_balance", auxPlayerBalance },
                { "tower_type", auxTowerType },
                { "tower_rooms", auxTowerRooms },
                { "hero_type", auxHeroType },
                { "hero_start_equipment", auxHeroStartEquipment },
            });
    }

    public void UpdateRunEnded(string runID, int runEndedLife, int currentCoins, (int spend, int earned) acumulatedCurrencyMoves, (int left, int cleared) rooms, TowerFloorInfo[] towerRooms, HeroType heroType, PlayerEquipment heroEndEquipment, OutcomeType outcomeType, Outcome outcome, RoomType[] clearedRooms)
    {
        var auxRunID = runID;
        var auxEndLives = runEndedLife;
        var auxPlayerBalance = new { keys = PlayerPrefs.GetInt("Keys", 0), coins = currentCoins };
        var auxTowerID = PlayerPrefs.GetInt("Dungeon", 0) switch
        {
            0 => "garden",
            1 => "ice",
            2 => "rockAndFire",
            _ => throw new NotImplementedException(),
        };

        var auxRoomLeftQuantity = rooms.left;
        var auxRoomClearedQuantity = rooms.cleared;

        var auxTowerRooms = towerRooms?.ToDictionary(
            x => $"floor_{Array.IndexOf(towerRooms, x)}",
            x => x.RoomTypes.Select(x => x.ToString()).ToArray());

        var auxHeroType = heroType switch
        {
            HeroType.Warrior => Consts.IDs.Analytics.HeroType.Warrior,
            HeroType.Wizard => Consts.IDs.Analytics.HeroType.Wizard,
            HeroType.Thief => Consts.IDs.Analytics.HeroType.Thief,
            _ => "None",
        };
        var auxHeroEndEquipment = heroEndEquipment
            ?.GetAllEquipment()
            ?.ToDictionary(x => x.Key, x => x.Value.Name);

        var auxOutcomeType = outcomeType switch
        {
            OutcomeType.Win => Consts.IDs.Analytics.RunEnd.OutcomeType.Win,
            OutcomeType.Loss => Consts.IDs.Analytics.RunEnd.OutcomeType.Loss,
            OutcomeType.None or _ => "None",
        };

        var auxOutcome = outcome switch
        {
            Outcome.BossDefeated => Consts.IDs.Analytics.RunEnd.Outcome.BossDefeated,
            Outcome.OutOfCoins => Consts.IDs.Analytics.RunEnd.Outcome.OutOfCoins,
            Outcome.OutOfLives => Consts.IDs.Analytics.RunEnd.Outcome.OutOfLives,
            Outcome.Quit => Consts.IDs.Analytics.RunEnd.Outcome.Quit,
            Outcome.None or _ => "None",
        };

        var auxTotalRooms = towerRooms.SelectMany(x => x.RoomTypes).Count();

        var roomsCleared = clearedRooms.Where(x => x is not RoomType.None)?.ToArray();
        var auxTotalRoomsSuccess = new Dictionary<string, string>();
        if (roomsCleared is not null and { Length: > 0 })
        { 
            for (int i = 0; i < roomsCleared.Count(); i++)
            {
                auxTotalRoomsSuccess.Add($"floor_{i}", roomsCleared[i].ToString());
            }
        }
        var auxTotalCoinsEarned = acumulatedCurrencyMoves.earned;
        var auxTotalCoinsSpend = acumulatedCurrencyMoves.spend;

        // Send the analytics
        _instance.SendPlayerEventUnified(
            Consts.IDs.Analytics.RunEnded,
            new Dictionary<string, object>()
            {
                { "run_id", auxRunID },
                { "tower_id", auxTowerID },
                { "run_player_end_balance", auxPlayerBalance },
                { "run_end_lives", auxEndLives },
                { "tower_rooms_left_quantity", auxRoomLeftQuantity },
                { "tower_rooms_cleared_quantity", auxRoomClearedQuantity },
                { "tower_rooms", auxTowerRooms },
                { "hero_type", auxHeroType },
                { "hero_end_equipment", auxHeroEndEquipment },
                { "run_outcome_type", auxOutcomeType },
                { "run_outcome", auxOutcome },
                { "total_rooms", auxTotalRooms },
                { "total_rooms_success", auxTotalRoomsSuccess },
                { "total_coins_earned", auxTotalCoinsEarned },
                { "total_coins_spent", auxTotalCoinsSpend }
            });
    }

    public void UpdateRoomEnded(ActivityResultType outcome, string roomType, string[] obstacles,
                                int coinsSpent, int coinsEarnt)
    {
        var obtaclesQuantity = 0;

        if (obstacles != null)
        {
            obtaclesQuantity = obstacles.Length;
        }

        _instance.SendPlayerEventUnified(Consts.IDs.Analytics.RoomEnded,
            new Dictionary<string, object>()
            {
                { "room_outcome", outcome.ToString()  },
                { "room_type",  roomType },
                { "obstacle_id", obstacles },
                { "obstacle_quantity", obtaclesQuantity },
                { "coins_spent", coinsSpent },
                { "coins_earnt", coinsEarnt },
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