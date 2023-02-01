using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.Networking;
using _DiceTower.Scripts.Testing;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using PlayFab;
using PlayFab.ClientModels;
using Timba.Patterns;
using UnityEditor;
using UnityEngine;

namespace _DiceTower.Scripts.DataClasses
{
    public class DataBaseManager : SingletonMonoBehaviour<DataBaseManager>, IService
    {
        [SerializeField] private DiceDB diceDB;
        [SerializeField] private TowersData towers;
        private bool _isDataLoaded = false;
        private RequestHandler _requestHandler;

        //THIS IS ONLY FOR TESTING BUT IT SHOULD BE REMOVED, OR MAKE IT UNITY EDITOR ONLY, THIS DATA SHOULDN'T BE INSIDE THE GAME
        [SerializeField] private TowerContainer towerContainer;

        private void Start()
        {
            _requestHandler = ServiceLocator.Instance.GetService<RequestHandler>();
            StartCoroutine(LoadDB());
        }

        private IEnumerator LoadDB()
        {
            yield return new WaitUntil(() => PlayFabSettings.staticPlayer.IsClientLoggedIn());

            if (TestingDiceTower.Instance.isServerLess)
            {
                _isDataLoaded = true;
                yield break;
            }

            _requestHandler.GetTitleData(new List<string>()
            {
                "TowersData"
            }, OnTowersDataLoaded);
        }

        private void OnTowersDataLoaded(GetTitleDataResult getTitleDataResult)
        {
            towers = JsonUtility.FromJson<TowersData>(getTitleDataResult.Data["TowersData"]);
            _isDataLoaded = true;
        }

        public TowerMap GetMainRoadTower(string id)
        {
            TowerMapScriptable towerMapScriptable = towerContainer.mainRoadTowers.First(x => x.towerMap.id == id);
            return towerMapScriptable == null ? null : towerMapScriptable.towerMap;
        }

        public TowersData GetTowersData()
        {
            return towers;
        }

        public Dice[] GetAllDices()
        {
            return diceDB.dices;
        }

        public Dice GetDice(string id)
        {
            return diceDB.dices.FirstOrDefault((x) => x.id == id);
        }


#if UNITY_EDITOR

        [Sirenix.OdinInspector.Button]
        public void GenerateDiceJson()
        {
            GenerateJson(diceDB);
        }

        public void GenerateJson<T>(T db)
        {
            string json = JsonUtility.ToJson(db);


            string path = $"{Application.dataPath}/_DiceTower/Jsons/{typeof(T).Name}.txt";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
        }

        [Sirenix.OdinInspector.Button]
        public void CreateDiceEnum()
        {
            string diceEnumName = "DiceEnum";
            var path = $"{Application.dataPath}/_DiceTower/Scripts/DataClasses/SharedModels/{diceEnumName}.cs";

            string enumStr = "namespace _DiceTower.Scripts.DataClasses.SharedModels \n" + "{";
            enumStr += "public enum " + $"{diceEnumName}" + "\n" +
                       "{\n";
            for (int i = 0; i < diceDB.dices.Length; i++)
            {
                enumStr += $"{diceDB.dices[i].id},\n";
            }

            enumStr += "}\n";
            enumStr += "}";

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.WriteAllText(path, enumStr);
            AssetDatabase.Refresh();
        }
#endif
        public bool IsReady()
        {
            return _isDataLoaded;
        }
    }
}