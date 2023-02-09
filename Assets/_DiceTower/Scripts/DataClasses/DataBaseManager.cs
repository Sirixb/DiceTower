using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.DataClasses.SharedModels;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using PixelCrushers;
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
        [SerializeField] private MinigameScriptable minigameScriptable;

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

        #region Mingames
        /// <summary> Get a random minigame according its minigame room type. This make a shuffle funcion maked by PixelCrushers</summary>
        public MinigameData GetRandomMinigameData(RoomType _minigameRoomType) { 
            var minigameRoom = minigameScriptable.GetMinigameRoom(_minigameRoomType);
            if (minigameRoom != null) {
                var minigames = new List<MinigameType>(minigameRoom.minigamesTypes);
                minigames.Shuffle();
                return minigameScriptable.GetMinigameData(_minigameRoomType, minigames[0]);
            } 
            else {
                Debug.LogWarning($"<color=red>Couldn't get any minigame of {nameof(RoomType)} in this {nameof(DataBaseManager)} </color>");
                return null;
            }
        }

        /// <summary> Intermediate to get a minigame data </summary>
        public MinigameData GetMinigameData(RoomType _minigameSegmentType, MinigameType _minigameType) =>
            minigameScriptable?.GetMinigameData(_minigameSegmentType, _minigameType);
        #endregion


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

            string enumStr = "namespace _DiceTower.Scripts.DataClasses.SharedModels \n" + "{\n";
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

        [Sirenix.OdinInspector.Button]
        public void CreateMinigameEnum() {
            string MinigameEnumName = "MinigameType";
            var path = $"{Application.dataPath}/_DiceTower/Scripts/DataClasses/SharedModels/{MinigameEnumName}.cs";

            string enumStr = "namespace _DiceTower.Scripts.DataClasses.SharedModels \n" + "{\n";
            enumStr += "    public enum " + $"{MinigameEnumName}" + "\n" +
                       "    {\n        None = 0,\n";
            for (int i = 0; i < minigameScriptable.minigameDatas.Length; i++) {
                enumStr += $"        {minigameScriptable.minigameDatas[i].minigameEnumName} {(i < minigameScriptable.minigameDatas.Length ? ",\n" : "")}";
            }

            enumStr += "    }\n";
            enumStr += "}";

            if (File.Exists(path)) {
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