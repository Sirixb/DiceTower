using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.DataClasses.SharedModels;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timba.Patterns;
using UnityEditor;
using UnityEngine;

namespace _DiceTower.Scripts.DataClasses {
    public class DataBaseManager : SingletonMonoBehaviour<DataBaseManager>, IService
    {
        [SerializeField] private DiceDB diceDB;
        [SerializeField] private TowersData towers;
        public MinigameDatabase MinigameDatabase { get; private set; }

        private bool _isDataLoaded = false;

        #region Testing Only
#if UNITY_EDITOR
        //THIS IS ONLY FOR TESTING BUT IT SHOULD BE REMOVED, OR MAKE IT UNITY EDITOR ONLY, THIS DATA SHOULDN'T BE INSIDE THE GAME
        [SerializeField] private TowerContainer towerContainer;
        [SerializeField] private MinigameLocalTitleData minigameLocalTitleData;

        public override void Awake() {
            base.Awake();
            MinigameDatabase = (MinigameDatabase)minigameLocalTitleData.MinigameDatabase.Clone();
        }
#endif
#endregion

        public void OnDataLoaded(Dictionary<string, string> result)
        {
            towers = JsonUtility.FromJson<TowersData>(result["TowersData"]);
            diceDB = JsonUtility.FromJson<DiceDB>(result["DiceDB"]);
            MinigameDatabase = JsonUtility.FromJson<MinigameDatabase>(result[MinigameDatabase.DATABASE_ID]);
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
            for (int i = 0; i < minigameLocalTitleData.MinigameDatabase.minigameDatas.Length; i++) {
                enumStr += $"        {minigameLocalTitleData.MinigameDatabase.minigameDatas[i].minigameEnumName} {(i < minigameLocalTitleData.MinigameDatabase.minigameDatas.Length ? ",\n" : "")}";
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