using System.Collections.Generic;
using System;
using UnityEngine;
using PlayFab;
using PlayFab.CloudScriptModels;

namespace _DiceTower.Scripts.Networking
{
    public class RequestHandler : MonoBehaviour, IService
    {
        public void CallFunction(string functionName, Dictionary<string, object> functionParameter)
        {
            PlayFabCloudScriptAPI.ExecuteFunction(new ExecuteFunctionRequest()
            {
                Entity = new PlayFab.CloudScriptModels.EntityKey()
                {
                    Id = PlayFabSettings.staticPlayer.EntityId, //Get this from when you logged in,
                    Type = PlayFabSettings.staticPlayer.EntityType, //Get this from when you logged in
                },
                FunctionName = functionName, //This should be the name of your Azure Function that you created.
                FunctionParameter = functionParameter, //This is the data that you would want to pass into your function. -> new Dictionary<string, object>() { { "id", "Tower1" } }
                GeneratePlayStreamEvent = false //Set this to true if you would like this call to show up in PlayStream
            }, (ExecuteFunctionResult result) =>
            {
                if (result.FunctionResultTooLarge ?? false)
                {
                    Debug.Log("This can happen if you exceed the limit that can be returned from an Azure Function, See PlayFab Limits Page for details.");
                    return;
                }
                Debug.Log($"The {result.FunctionName} function took {result.ExecutionTimeMilliseconds} to complete");
                Debug.Log($"Result: {result.FunctionResult.ToString()}");
            }, (PlayFabError error) =>
            {
                Debug.Log($"Opps Something went wrong: {error.GenerateErrorReport()}");
            });
        }

        public bool IsReady()
        {
            throw new System.NotImplementedException();
        }

        public void MakeRequest(Action startBattleCallback)
        {
            startBattleCallback?.Invoke();
        }
    }
}