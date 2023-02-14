using _DiceTower.Scripts.DataClasses.SharedModels;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;

namespace _DiceTower.Scripts.DataClasses.DataScriptables {
    /// <summary> ONLY USED TO MAKE MINIGAME TITLEDATA TO USE IN PLAYFAB </summary>
    [CreateAssetMenu(fileName = nameof(MinigameLocalTitleData), menuName = "DiceTowerScriptables/MinigameDatabase")]
    public class MinigameLocalTitleData : ScriptableObject {
        [field: SerializeField] public MinigameDatabase MinigameDatabase { get; set; }

        private DataBaseManager DataBaseManager { get; set; }

#if UNITY_EDITOR
        /// <summary>
        /// Generates a JSON file from the MinigameDatabase object of this ScriptableObject.
        /// </summary>
        [Sirenix.OdinInspector.Button]
        public void GenerateJson() {
            string json = JsonUtility.ToJson(MinigameDatabase, true);

            string path = $"{Application.dataPath}/_DiceTower/Jsons/{name}.txt";
            if (File.Exists(path)) File.Delete(path);

            File.WriteAllText(path, json);
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
#endif
    }
}