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
using PlayFab.Samples;
using PlayFab.ServerModels;

namespace CBS_Azure_Functions;

public static class TrapRequest
{
    [FunctionName("TrapRequest")]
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
        int playerTile = data.FunctionArgument.Keys["playerTile"];
        int stepNumber = data.FunctionArgument.Keys["stepNumber"];

        var dataResult =
            await PlayfabMethods.GetPlayerData<GetUserDataResult>(playfabID, PlayfabMethods.PlayerTowerProgress);
        PlayerTowerProgress playerTower =
            JsonConvert.DeserializeObject<PlayerTowerProgress>(dataResult.Data[PlayfabMethods.PlayerTowerProgress]
                .Value);


        (TrapResponse trapResponse, playerTower) = ServerUtilities.TrapUtility(playerTile, stepNumber, playerTower);

        UpdateUserDataResult result =
            await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress, playerTower);

        string responseMessage = JsonConvert.SerializeObject(trapResponse);
        return new OkObjectResult(responseMessage);
    }
}