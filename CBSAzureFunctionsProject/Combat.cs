using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.Samples;
using PlayFab.ServerModels;

namespace CBS_Azure_Functions;

public static class Combat
{
    [FunctionName("Combat")]
    public static async Task<IActionResult> RunAsync(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)]
        HttpRequest req, ILogger log)
    {
        log.LogInformation("C# HTTP trigger function processed a request.");
        //Get context
        var context =
            JsonConvert.DeserializeObject<FunctionExecutionContext<dynamic>>(await req.ReadAsStringAsync());
        var args = context.FunctionArgument;
        var playfabID = context.CallerEntityProfile.Lineage.MasterPlayerAccountId;
        //Get RequestBody
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        dynamic data = JsonConvert.DeserializeObject(requestBody);
        //Get from post
        bool isBet = data.FunctionArgument.Keys["isBet"];

        var dataResult =
            await PlayfabMethods.GetPlayerData<GetUserDataResult>(playfabID, PlayfabMethods.PlayerTowerProgress);
        PlayerTowerProgress playerTower =
            JsonConvert.DeserializeObject<PlayerTowerProgress>(dataResult.Data[PlayfabMethods.PlayerTowerProgress]
                .Value);
        List<string> keys = new List<string>() { PlayfabMethods.DiceDB };
        var titleData = await PlayfabMethods.GetTitleData(keys);

        if (!titleData.ContainsKey(PlayfabMethods.DiceDB))
        {
            return new OkObjectResult("Why is DiceDB empty?");
        }

        DiceDB diceDb = JsonConvert.DeserializeObject<DiceDB>(titleData[PlayfabMethods.DiceDB]);

        (CombatResponse combatResponse, playerTower) = ServerUtilities.Combat(playerTower, isBet, diceDb);

        UpdateUserDataResult result =
            await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress, playerTower);

        string responseMessage = JsonConvert.SerializeObject(combatResponse);
        return new OkObjectResult(responseMessage);
    }
}