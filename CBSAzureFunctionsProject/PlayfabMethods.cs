using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ServerModels;

namespace CBS_Azure_Functions;

public static class PlayfabMethods
{
    // [FunctionName("PlayfabMethods")]
    // public static async Task<IActionResult> RunAsync(
    //     [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req, ILogger log)
    // {
    //     log.LogInformation("C# HTTP trigger function processed a request.");
    //
    //     string name = req.Query["name"];
    //
    //     string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
    //     dynamic data = JsonConvert.DeserializeObject(requestBody);
    //     name = name ?? data?.name;
    //
    //     return name != null
    //         ? (ActionResult)new OkObjectResult($"Hello, {name}")
    //         : new BadRequestObjectResult("Please pass a name on the query string or in the request body");
    //     
    // }

    public const string PlayerTowerProgress = "PlayerTowerProgress";
    public const string TowersData = "TowersData";
    public const string DiceDB = "DiceDB";

    public static PlayFabApiSettings FabSettingAPI = new PlayFabApiSettings
    {
        TitleId =
            "BB218",
        DeveloperSecretKey =
            "Z9PWPCIOWD7X4A6IXABIAH1YBF64O6ZES5C9XNP63N87UGJTIK"
    };


    public static async Task<PlayFabResult<ModifyUserVirtualCurrencyResult>> AddVirtualCurrency(string playfabID,
        int amount)
    {
        var serverApi = new PlayFabServerInstanceAPI(FabSettingAPI);
        var currecyRequest = new AddUserVirtualCurrencyRequest
        {
            PlayFabId = playfabID,
            Amount = amount, //treasure.prizes[random].amount,
            VirtualCurrency = "SO"
        };

        var result = await serverApi.AddUserVirtualCurrencyAsync(currecyRequest);
        return result;
    }

    public static async Task<UpdateUserDataResult> SavePlayerData<T>(string profileID, string playerDataKey,
        T dailyObject)
    {
        var serverApi = new PlayFabServerInstanceAPI(FabSettingAPI);
        var indexRawData = JsonConvert.SerializeObject(dailyObject);

        var playerData = new Dictionary<string, string>();
        playerData[playerDataKey] = indexRawData;

        var updateDataRequest = new UpdateUserInternalDataRequest
        {
            PlayFabId = profileID,
            Data = playerData
        };

        var result = await serverApi.UpdateUserInternalDataAsync(updateDataRequest);
        return result.Result;
    }

    public static async Task<GetUserDataResult> GetPlayerData<T>(string profileID, string playerDataKey)
    {
        var serverApi = new PlayFabServerInstanceAPI(FabSettingAPI);
        var playerData = new Dictionary<string, string>();

        var updateDataRequest = new GetUserDataRequest()
        {
            PlayFabId = profileID,
            Keys = new List<string>() { playerDataKey }
        };

        var result = await serverApi.GetUserInternalDataAsync(updateDataRequest);
        return result.Result;
    }

    public static async Task<Dictionary<string, string>> GetInternalTitleData(List<string> keys)
    {
        var serverApi = new PlayFabServerInstanceAPI(FabSettingAPI);

        //Create request
        var request = new GetTitleDataRequest
        {
            Keys = keys //new List<string>() { towerName }
        };
        //Send request
        var getTitleData = await serverApi.GetTitleInternalDataAsync(request);

        return getTitleData.Result.Data;
    }

    public static async Task<Dictionary<string, string>> GetTitleData(List<string> keys)
    {
        var serverApi = new PlayFabServerInstanceAPI(FabSettingAPI);

        //Create request
        var request = new GetTitleDataRequest
        {
            Keys = keys //new List<string>() { towerName }
        };
        //Send request
        var getTitleData = await serverApi.GetTitleDataAsync(request);

        return getTitleData.Result.Data;
    }
}