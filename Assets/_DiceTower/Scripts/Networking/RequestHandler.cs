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
        /// <summary>
        /// SendRequest will make a request to PlayFab with the provided function name and parameters and calls the provided callback with the result.
        /// </summary>
        /// <typeparam name="T">Generic type parameter.</typeparam>
        /// <param name="functionName">The name of the cloudscript function to call.</param>
        /// <param name="functionParameter">The parameters to pass to the cloudscript.</param>
        /// <param name="callback">A callback function to call when the result is received.</param>
        public void SendRequest<T>(string functionName, Dictionary<string, object> functionParameter,
            Action<T> callback);

        /// <summary>
        /// Gets the title data from PlayFab using the provided keys and calls the provided callback with the result.
        /// </summary>
        /// <param name="keys">A list of keys to get the data for.</param>
        /// <param name="onTitleReceived">A callback function to call when the result is received.</param>
        public void GetTitleData(List<string> keys, Action<Dictionary<string,string>> onTitleReceived);
    }
}