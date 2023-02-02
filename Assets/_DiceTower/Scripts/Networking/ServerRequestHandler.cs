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

        // public void SendRequest(string functionName, Dictionary<string, object> functionParameter,
        //     Action<ExecuteFunctionResult> callback)
        // {
        //     
        //     PlayFabCloudScriptAPI.ExecuteFunction(new ExecuteFunctionRequest()
        //     {
        //         FunctionName = functionName, //This should be the name of your Azure Function that you created.
        //         FunctionParameter = new
        //         {
        //             Keys = functionParameter
        //         },
        //         //This is the data that you would want to pass into your function. -> new Dictionary<string, object>() { { "id", "Tower1" } }
        //         //GeneratePlayStreamEvent = false //Set this to true if you would like this call to show up in PlayStream
        //     }, (ExecuteFunctionResult result) =>
        //     {
        //         if (result.FunctionResultTooLarge ?? false)
        //         {
        //             Debug.Log(
        //                 "This can happen if you exceed the limit that can be returned from an Azure Function, See PlayFab Limits Page for details.");
        //             return;
        //         }
        //
        //         callback?.Invoke(result);
        //         Debug.Log($"The {result.FunctionName} function took {result.ExecutionTimeMilliseconds} to complete");
        //         Debug.Log($"Result: {result.FunctionResult}");
        //     }, (PlayFabError error) =>
        //     {
        //         Debug.Log($"FunctionName:{functionName}");
        //         Debug.Log($"Opps Something went wrong: {error.GenerateErrorReport()}");
        //     });
        // }
        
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
        
        public void GetTitleData(List<string> keys, Action<Dictionary<string,string>> onTitleReceived)
        {
            GetTitleDataRequest getTitleDataRequest = new GetTitleDataRequest() { Keys = keys };
            PlayFabClientAPI.GetTitleData(getTitleDataRequest, (result) => { onTitleReceived?.Invoke(result.Data); },
                (PlayFabError error) => { Debug.Log($"Opps Something went wrong: {error.GenerateErrorReport()}"); });
        }

        public bool IsReady()
        {
            return true;
        }
    }
}
