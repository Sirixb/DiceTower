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

        var context =
            JsonConvert.DeserializeObject<FunctionExecutionContext<dynamic>>(await req.ReadAsStringAsync());
        var args = context.FunctionArgument;
        var playfabID = context.CallerEntityProfile.Lineage.MasterPlayerAccountId;
        //Get RequestBody
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        dynamic data = JsonConvert.DeserializeObject(requestBody);
        //Get from post
        int roomIndex = data.FunctionArgument.Keys["roomIndex"];

        var dataResult =
            await PlayfabMethods.GetPlayerData<GetUserDataResult>(playfabID, PlayfabMethods.PlayerTowerProgress);
        PlayerTowerProgress playerTower =
            JsonConvert.DeserializeObject<PlayerTowerProgress>(
                dataResult.Data[PlayfabMethods.PlayerTowerProgress].Value);

        playerTower.TowerProgress[playerTower.CurrentFloor].SelectedRoom = roomIndex;
        
        //TODO VALIDATE THAT THE PLAYER HAS ENOUGH MONEY TO ENTER THE ROOM
        //this is the cost to enter the room
        playerTower.PlayerData.gold -= playerTower.TowerMap.floors[playerTower.CurrentFloor].RoomData[roomIndex].betCost;

//TODO VALIDATE THAT THE TOWER HAS THAT AMOUNT OF ROOMS
        var updatedData =
            await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress, playerTower);


        // var roomDataStr =
        //     await PlayfabMethods.GetInternalTitleData(new List<string>() { playerTower.TowerId });
        // TowerMap map =
        //     JsonConvert.DeserializeObject<TowerMap>(roomDataStr[playerTower.TowerId]);

        RoomData roomData = playerTower.TowerMap.floors[playerTower.CurrentFloor]
            .RoomData[playerTower.TowerProgress[playerTower.CurrentFloor].SelectedRoom];

        EnterRoomResponse response = new EnterRoomResponse();
        response.roomData = roomData;
        response.floor = playerTower.CurrentFloor;
        response.roomIndex = roomIndex;

        string responseStr = JsonConvert.SerializeObject(response);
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