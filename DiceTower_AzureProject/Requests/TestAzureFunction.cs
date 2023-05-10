using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Timba.DiceTower.AzureFunctions.PlayerData;
using PlayFab.Samples;
using DiceTowerNew;
using DiceTower.Shared;
using System.Collections.Generic;

namespace Timba.DiceTower.AzureFunctions;

public static class TestAzureFunction
{
    [FunctionName("TestAzureFunction")]
    public static async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req,
        ILogger _log)
    {

        _log.LogInformation($"{nameof(TestAzureFunction)} : STARTED");

        var context = JsonConvert.DeserializeObject<FunctionExecutionContext<dynamic>>(await req.ReadAsStringAsync());
        var playfabID = context.CallerEntityProfile.Lineage.MasterPlayerAccountId;

        // Get RequestBody
        dynamic data = JsonConvert.DeserializeObject(await new StreamReader(req.Body).ReadToEndAsync());

        var secretkey = Environment.GetEnvironmentVariable("PLAYFAB_DEV_SECRET_KEY", EnvironmentVariableTarget.Process);

        var playerDataResult = await AzurePlayerDataHelper.GetPlayerData(
            playfabID, 
            new[] { nameof(TestData) }, 
            _log,
            new Dictionary<string, object>() { { nameof(TestData), new TestData("El Bicho", 7) } } );

        TestData playerData = null;
        if (playerDataResult is not null) { 
            playerData = JsonConvert.DeserializeObject<TestData>(playerDataResult.Data[nameof(TestData)].Value);
            var currency = await AzurePlayerDataHelper.ModifyCurrency(playfabID, CurrencyType.CO, 15, _log);
        } 
        
        else _log.LogWarning($"Couldn't create {nameof(TestData)}");


        S2C_ReqCurrency _response = null;

        return new OkObjectResult(_response);
    }

    public class TestData {
        public string id;
        public int numerito;

        public TestData(string id, int numerito) {
            this.id = id;
            this.numerito = numerito;
        }
    }
}
