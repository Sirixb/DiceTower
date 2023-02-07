using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using CBS_Azure_Functions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.Samples;
using PlayFab.ServerModels;

namespace Timba.Function
{
    public static class SelectTower
    {
        [FunctionName("SelectTower")]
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

            string towerName = data.FunctionArgument.Keys["towerName"];


            var serverApi = new PlayFabServerInstanceAPI(PlayfabMethods.FabSettingAPI);

            //Create request
            var request = new GetTitleDataRequest
            {
                Keys = new List<string>() { towerName }
            };
            //Send request
            var getTitleData = await serverApi.GetTitleInternalDataAsync(request);
            //Get result data
            var resultData = getTitleData.Result.Data;
            string responseMessage;
            //Check if data exist
            if (resultData.ContainsKey(towerName))
            {
                if (!string.IsNullOrEmpty(resultData[towerName]))
                {
                    TowerMap towerMap = JsonConvert.DeserializeObject<TowerMap>(resultData[towerName]);
                    TowerMap playerTowerMap=ServerUtilities.CreateTower(towerMap);
                    responseMessage = JsonConvert.SerializeObject(playerTowerMap);
//TODO VALIDATE IF THE PLAYER CAN ENTER THIS TOWER
                    PlayerTowerProgress currentTowerData = new PlayerTowerProgress();
                    currentTowerData.CurrentFloor = 0;
                    currentTowerData.PlayerData.gold = 10;
                    currentTowerData.TowerId = towerMap.id;
                    currentTowerData.TowerProgress = new TowerProgress[towerMap.floors.Count];
                    currentTowerData.TowerMap = playerTowerMap;
                    for (int i = 0; i < playerTowerMap.floors.Count; i++)
                    {
                        currentTowerData.TowerProgress[i] = new TowerProgress();
                    }

//it Creates player data
                    UpdateUserDataResult dataResult =
                        await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress,
                            currentTowerData);


                    return new OkObjectResult(responseMessage);
                }
            }

            responseMessage = "Something Wrong";

            return new OkObjectResult(responseMessage);
        }
    }
}