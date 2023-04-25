using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.Testing;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.CloudScriptModels;
using Timba.Patterns;
using UnityEngine;

namespace _DiceTower.Scripts.Networking
{
    public class LocalRequestHandler : MonoBehaviour, IRequestHandler
    {
        private LocalServer.LocalServer _localServer;

        private void OnEnable()
        {
            _localServer = gameObject.AddComponent<LocalServer.LocalServer>();
        }
        /// <summary>
        /// Sends a request to the local server.
        /// </summary>
        /// <typeparam name="T">The type of the returned object.</typeparam>
        /// <param name="functionName">The name of the function to call.</param>
        /// <param name="functionParameter">The function parameters.</param>
        /// <param name="callback">The callback action.</param>
        public void SendRequest<T>(string functionName, Dictionary<string, object> functionParameter,
            Action<T> callback)
        {
            switch (functionName)
            {
                case nameof(_localServer.SelectTower):
                    callback.Invoke(_localServer.SelectTower<T>(functionParameter));
                    break;
                case nameof(_localServer.Roulette):
                    callback.Invoke(_localServer.Roulette<T>(functionParameter));
                    break;
                case nameof(_localServer.Combat):
                    callback.Invoke(_localServer.Combat<T>(functionParameter));
                    break;
                case nameof(_localServer.EnterRoom):
                    callback.Invoke(_localServer.EnterRoom<T>(functionParameter));
                    break;
                case nameof(_localServer.CompleteRoom):
                    callback.Invoke(_localServer.CompleteRoom<T>(functionParameter));
                    break;
                case nameof(_localServer.NpcRequest):
                    callback.Invoke(_localServer.NpcRequest<T>(functionParameter));
                    break;

                case nameof(_localServer.RPSRequest):
                    callback.Invoke(_localServer.RPSRequest<T>(functionParameter));
                    break;
                case nameof(_localServer.TilesAnsTrapsRequest):
                    callback.Invoke(_localServer.TilesAnsTrapsRequest<T>(functionParameter));
                    break;
                case nameof(_localServer.TSWRequest):
                    callback.Invoke(_localServer.TSWRequest<T>(functionParameter));
                    break;
                case nameof(_localServer.GetDices):
                    callback.Invoke(_localServer.GetDices<T>(functionParameter));
                    break;

                default: 
                    Debug.LogWarning($"<color=red>Couldn't get any request of name {functionName}</color>");
                    break;
            }
        }
        /// <summary>
        /// Gets the title data associated with the given keys.
        /// </summary>
        /// <param name="keys">The keys.</param>
        /// <param name="onTitleReceived">The callback action.</param>
        public void GetTitleData(List<string> keys, Action<Dictionary<string, string>> onTitleReceived)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (keys.Contains("TowersData"))
            {
                dictionary.Add("TowersData", _localServer.LoadTowers());
            }

            if (keys.Contains("DiceDB"))
            {
                dictionary.Add("DiceDB", _localServer.LoadDiceDB());
            }
            
            if (keys.Contains(MinigameDatabase.DATABASE_ID))
                dictionary.Add(MinigameDatabase.DATABASE_ID, _localServer.LoadMinigameDB());

            onTitleReceived?.Invoke(dictionary);
        }
        /// <summary>
        /// Checks if the request handler is ready.
        /// </summary>
        /// <returns>Returns true if the request handler is ready.</returns>
        public bool IsReady()
        {
            return true;
        }
    }
}