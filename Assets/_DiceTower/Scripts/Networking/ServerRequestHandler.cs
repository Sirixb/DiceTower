using System;
using System.Collections.Generic;
using _DiceTower.Scripts.Testing;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.CloudScriptModels;
using Unity.Plastic.Newtonsoft.Json;
using UnityEngine;

namespace _DiceTower.Scripts.Networking
{
    public class ServerRequestHandler : MonoBehaviour, IRequestHandler
    {
        /// <summary>
        /// Sends a request to the PlayFab Cloud Script
        /// </summary>
        /// <typeparam name="T">Type of the callback result</typeparam>
        /// <param name="functionName">Name of the Azure Function</param>
        /// <param name="functionParameter">The data to be passed into the function</param>
        /// <param name="callback">The callback containing the result of the function</param>
        public void SendRequest<T>(string functionName, Dictionary<string, object> functionParameter,
            Action<T> callback)
        {
            
            PlayFabCloudScriptAPI.ExecuteFunction(new ExecuteFunctionRequest()
            {
                FunctionName = functionName, //This should be the name of your Azure Function that you created.
                FunctionParameter = new
                {
                    Keys = functionParameter
                },
                //This is the data that you would want to pass into your function. -> new Dictionary<string, object>() { { "id", "Tower1" } }
                //GeneratePlayStreamEvent = false //Set this to true if you would like this call to show up in PlayStream
            }, (ExecuteFunctionResult result) =>
            {
                if (result.FunctionResultTooLarge ?? false)
                {
                    Debug.Log(
                        "This can happen if you exceed the limit that can be returned from an Azure Function, See PlayFab Limits Page for details.");
                    return;
                }

                T deserializedResult = JsonConvert.DeserializeObject<T>(result.FunctionResult.ToString());
                callback?.Invoke(deserializedResult);
                
                Debug.Log($"The {result.FunctionName} function took {result.ExecutionTimeMilliseconds} to complete");
                Debug.Log($"Result: {result.FunctionResult}");
            }, (PlayFabError error) =>
            {
                Debug.Log($"FunctionName:{functionName}");
                Debug.Log($"Opps Something went wrong: {error.GenerateErrorReport()}");
            });
        }
        /// <summary>
        /// Gets the title data from the PlayFab servers
        /// </summary>
        /// <param name="keys">The list of keys to be retrieved from the server</param>
        /// <param name="onTitleReceived">Callback containing the result of the request</param>
        public void GetTitleData(List<string> keys, Action<Dictionary<string,string>> onTitleReceived)
        {
            GetTitleDataRequest getTitleDataRequest = new GetTitleDataRequest() { Keys = keys };
            PlayFabClientAPI.GetTitleData(getTitleDataRequest, (result) => { onTitleReceived?.Invoke(result.Data); },
                (PlayFabError error) => { Debug.Log($"Opps Something went wrong: {error.GenerateErrorReport()}"); });
        }
        /// <summary>
        /// Checks if the request handler is ready to send requests
        /// </summary>
        /// <returns>Returns true if ready to send requests</returns>
        public bool IsReady()
        {
            return true;
        }
    }
}
