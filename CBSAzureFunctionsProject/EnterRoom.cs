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
using Timba.Function;

namespace CBS_Azure_Functions;

public static class EnterRoom
{
    [FunctionName("EnterRoom")]
    public static async Task<IActionResult> RunAsync(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)]
        HttpRequest req, ILogger log)
    {
        log.LogInformation("C# HTTP trigger function processed a request.");

        var context = JsonConvert.DeserializeObject<FunctionExecutionContext<dynamic>>(await req.ReadAsStringAsync());
        var args = context.FunctionArgument;
        var playfabID = context.CallerEntityProfile.Lineage.MasterPlayerAccountId;

        //Get RequestBody
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        dynamic data = JsonConvert.DeserializeObject(requestBody);
        var dataResult = await PlayfabMethods.GetPlayerData<GetUserDataResult>(playfabID, PlayfabMethods.PlayerTowerProgress);

        PlayerTowerProgress playerTower = JsonConvert.DeserializeObject<PlayerTowerProgress>(
            dataResult.Data[PlayfabMethods.PlayerTowerProgress].Value);

        //Get from post
        int roomIndex = data.FunctionArgument.Keys["roomIndex"];
        var minigameDBSerialized = await PlayfabMethods.GetTitleData(new List<string>(){ "MinigameDB" });

        var minigameDB = JsonConvert.DeserializeObject<MinigameDatabase>(minigameDBSerialized["MinigameDB"]);
        (EnterRoomResponse enterRoomResponse, playerTower) = ServerUtilities.EnterRoomUtility(playerTower, minigameDB, roomIndex);
        
        var updatedData = await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress, playerTower);

        string responseStr = JsonConvert.SerializeObject(enterRoomResponse);
        return responseStr != null
            ? (ActionResult)new OkObjectResult(responseStr)
            : new BadRequestObjectResult("Something wrong");
    }

//THIS FUNCTIO SHOULD NOT BE CALLED ON CLIENT SIDE ONLY IN SERVER SIDE
    [FunctionName("CompleteRoom")]
    public static async Task<IActionResult> CompleteRoomRunAsync(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)]
        HttpRequest req, ILogger log)
    {
        log.LogInformation("C# HTTP trigger function processed a request.");

        var context =
            JsonConvert.DeserializeObject<FunctionExecutionContext<dynamic>>(await req.ReadAsStringAsync());
        var args = context.FunctionArgument;
        var playfabID = context.CallerEntityProfile.Lineage.MasterPlayerAccountId;
        //Get RequestBody
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        dynamic data = JsonConvert.DeserializeObject(requestBody);
        //Get from post
        int floor = data.FunctionArgument.Keys["floor"];

        var dataResult =
            await PlayfabMethods.GetPlayerData<GetUserDataResult>(playfabID, PlayfabMethods.PlayerTowerProgress);
        PlayerTowerProgress playerTower =
            JsonConvert.DeserializeObject<PlayerTowerProgress>(
                dataResult.Data[PlayfabMethods.PlayerTowerProgress].Value);
        if (playerTower.CurrentFloor != floor)
        {
            return new BadRequestObjectResult("This is not the current floor");
        }

        playerTower.TowerProgress[playerTower.CurrentFloor].IsCompleted = true;
        playerTower.CurrentFloor++;

        var updatedData =
            await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress, playerTower);

        CompletedRoomResponse completedRoomResponse = new CompletedRoomResponse();
        completedRoomResponse.newFloor = playerTower.CurrentFloor;
        string responseStr = JsonConvert.SerializeObject(completedRoomResponse);
        return responseStr != null
            ? (ActionResult)new OkObjectResult(responseStr)
            : new BadRequestObjectResult("Something wrong");
    }
}