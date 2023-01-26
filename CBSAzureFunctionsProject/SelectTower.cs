using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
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
        private static PlayFabApiSettings FabSettingAPI = new PlayFabApiSettings
        {
            TitleId =
                "BB218",
            DeveloperSecretKey =
                "Z9PWPCIOWD7X4A6IXABIAH1YBF64O6ZES5C9XNP63N87UGJTIK"
        };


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


            var serverApi = new PlayFabServerInstanceAPI(FabSettingAPI);

            //Create request
            var request = new GetTitleDataRequest
            {
                Keys = new List<string>() { towerName }
            };
            //Send request
            var getTitleData = await serverApi.GetTitleDataAsync(request);
            //Get result data
            var resultData = getTitleData.Result.Data;
            string responseMessage;
            //Check if data exist
            if (resultData.ContainsKey(towerName))
            {
                if (!string.IsNullOrEmpty(resultData[towerName]))
                {
                    dynamic TowerData = JsonConvert.DeserializeObject(resultData[towerName]);
                    responseMessage = JsonConvert.SerializeObject(TowerData);

//TODO VALIDATE IF THE PLAYER CAN ENTER THIS TOWER
                    CurrentTowerData currentTowerData = new CurrentTowerData();
                    currentTowerData.CurrentFloor = 0;
                    currentTowerData.CurrencyAmount = 10;
                    currentTowerData.TowerId = TowerData.Id;
                    currentTowerData.TowerProgress = new TowerProgress[TowerData.layers.Count];
                    for (int i = 0; i < TowerData.layers.Count; i++)
                    {
                        currentTowerData.TowerProgress[i] = new TowerProgress();
                    }

//it Creates player data
                    UpdateUserDataResult dataResult = await SavePlayerData(playfabID,"CurrentTowerData",currentTowerData);


                    return new OkObjectResult(responseMessage);
                }
            }

            responseMessage = "Something Wrong";

            return new OkObjectResult(responseMessage);
        }


        private static async Task<UpdateUserDataResult> SavePlayerData<T>(string profileID, string playerDataKey,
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
    }

    public class CurrentTowerData
    {
        public int CurrentFloor;
        public int CurrencyAmount;
        public string TowerId;
        public TowerProgress[] TowerProgress;
    }

    public class TowerProgress
    {
        public int SelectedRoom;
        public bool IsCompleted;

        public TowerProgress()
        {
            SelectedRoom = -1;
            IsCompleted = false;
        }
    }

    public class ResponseTower
    {
    }
}