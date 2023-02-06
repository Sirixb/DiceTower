using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ServerModels;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using CBS_Azure_Functions;
using CBS.Functions;
using PlayFab.Samples;

namespace Timba.Function
{
    public static class RouletteInGame
    {
        // Playfab settings based on Azure environment variables
        private static PlayFabApiSettings FabSettingAPI = new PlayFabApiSettings
        {
            TitleId =
                "BB218",
            DeveloperSecretKey =
                "Z9PWPCIOWD7X4A6IXABIAH1YBF64O6ZES5C9XNP63N87UGJTIK"
        };

        [FunctionName("RouletteInGame")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)]
            HttpRequest req,
            ILogger log)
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
            int layerIndex = data.FunctionArgument.Keys["layerIndex"];
            int roomIndex = data.FunctionArgument.Keys["roomIndex"];

            var dataResult =
                await PlayfabMethods.GetPlayerData<GetUserDataResult>(playfabID, PlayfabMethods.PlayerTowerProgress);
            PlayerTowerProgress playerTower =
                JsonConvert.DeserializeObject<PlayerTowerProgress>(dataResult.Data[PlayfabMethods.PlayerTowerProgress]
                    .Value);
            string towerId = playerTower.TowerId;

            //Get an instance of playfab server API
            var serverApi = new PlayFabServerInstanceAPI(FabSettingAPI);

            // var resultData =
            //     await PlayfabMethods.GetInternalTitleData(new List<string>() { towerId });
            string responseMessage;

            TreasureData treasure = playerTower.TowerMap.floors[layerIndex].RoomData[roomIndex].Treasure;
            Random r = new Random();
            int random = r.Next(0, treasure.prizes.Count);
            RouletteResponse rouletteResponse = new RouletteResponse
                { rouletteData = treasure, chosen = treasure.prizes[random] };

            //
            // var currecyRequest = new AddUserVirtualCurrencyRequest
            // {
            //     PlayFabId = playfabID,
            //     Amount = treasure.prizes[random].amount,
            //     VirtualCurrency = "SO"
            // };
            //
            // await serverApi.AddUserVirtualCurrencyAsync(currecyRequest);
            playerTower.CurrencyAmount += treasure.prizes[random].amount;
            UpdateUserDataResult result = await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress, playerTower);
            
            responseMessage = JsonConvert.SerializeObject(rouletteResponse);
            return new OkObjectResult(responseMessage);
        }
    }
}