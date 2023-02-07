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

            //Send request
            var resultData = await PlayfabMethods.GetInternalTitleData(new List<string>() { towerName });
            string responseMessage;
            //Check if data exist
            if (resultData.ContainsKey(towerName))
            {
                if (!string.IsNullOrEmpty(resultData[towerName]))
                {
                    TowerMap towerMap = JsonConvert.DeserializeObject<TowerMap>(resultData[towerName]);
//TODO VALIDATE IF THE PLAYER CAN ENTER THIS TOWER
                    PlayerTowerProgress currentTowerData = ServerUtilities.CreatePlayerProgress(towerMap);

//it Creates player data
                    UpdateUserDataResult dataResult =
                        await PlayfabMethods.SavePlayerData(playfabID, PlayfabMethods.PlayerTowerProgress,
                            currentTowerData);


                    responseMessage = JsonConvert.SerializeObject(currentTowerData);
                    return new OkObjectResult(responseMessage);
                }
            }

            responseMessage = "Something Wrong";

            return new OkObjectResult(responseMessage);
        }
    }
}