using System.Collections.Generic;
using System;
using _DiceTower.Scripts.Testing;
using Codice.CM.Common;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.CloudScriptModels;
using PlayFabError = PlayFab.PlayFabError;

namespace _DiceTower.Scripts.Networking
{
    public interface IRequestHandler : IService
    {
        public void SendRequest<T>(string functionName, Dictionary<string, object> functionParameter,
            Action<T> callback);


        public void GetTitleData(List<string> keys, Action<Dictionary<string,string>> onTitleReceived);
    }
}