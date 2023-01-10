using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace _DiceTower.Scripts.DataClasses
{
    public class DataBaseManager : MonoBehaviour, IService
    {
        [SerializeField] private DiceDB diceDB;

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
#endif
        public bool IsReady()
        {
            return true;
        }
    }
}