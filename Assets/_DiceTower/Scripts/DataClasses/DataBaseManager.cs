using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.DataClasses.SharedModels;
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

        //THIS IS ONLY FOR TESTING BUT IT SHOULD BE REMOVED, OR MAKE IT UNITY EDITOR ONLY, THIS DATA SHOULDN'T BE INSIDE THE GAME
        [SerializeField] private TowerContainer towerContainer;


        public void OnDataLoaded(Dictionary<string, string> result)
        {
            towers = JsonUtility.FromJson<TowersData>(result["TowersData"]);
            diceDB = JsonUtility.FromJson<DiceDB>(result["DiceDB"]);
            _isDataLoaded = true;
        }

        public TowerMap GetMainRoadTower(string id)
        {
            TowerMapScriptable towerMapScriptable = towerContainer.mainRoadTowers.First(x => x.towerMap.id == id);
            return towerMapScriptable == null ? null : (TowerMap)towerMapScriptable.towerMap.Clone();
        }

        public TowersData GetTowersData()
        {
            return towers;
        }

        public DiceDB GetAllDices()
        {
            return diceDB;
        }

        public Dice GetDice(DiceEnum id)
        {
            return GetDice(id.ToString());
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