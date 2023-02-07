using System;
using System.Collections.Generic;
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

        private void Start()
        {
            _localServer = gameObject.AddComponent<LocalServer.LocalServer>();
        }

        public void SendRequest<T>(string functionName, Dictionary<string, object> functionParameter,
            Action<T> callback)
        {
            switch (functionName)
            {
                case "SelectTower":
                    callback.Invoke(_localServer.SelectTower<T>(functionParameter));
                    break;
                case "Roulette":
                    callback.Invoke(_localServer.Roulette<T>(functionParameter));
                    break;
                case "Combat":
                    callback.Invoke(_localServer.Combat<T>(functionParameter));
                    break;
                case "EnterRoom":
                    callback.Invoke(_localServer.EnterRoom<T>(functionParameter));
                    break;
                case "CompleteRoom":
                    callback.Invoke(_localServer.CompleteRoom<T>(functionParameter));
                    break;
                case nameof(_localServer.NPCPost):
                    callback.Invoke(_localServer.NPCPost<T>(functionParameter));
                    break;
            }
        }

        public void GetTitleData(List<string> keys, Action<Dictionary<string, string>> onTitleReceived)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (keys.Contains("TowersData"))
            {
                dictionary.Add("TowersData", _localServer.LoadTowers());
            }

            onTitleReceived?.Invoke(dictionary);
        }

        public bool IsReady()
        {
            return true;
        }
    }
}