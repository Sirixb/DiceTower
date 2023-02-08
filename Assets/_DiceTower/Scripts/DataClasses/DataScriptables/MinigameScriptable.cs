using _DiceTower.Scripts.DataClasses.SharedModels;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace _DiceTower.Scripts.DataClasses.DataScriptables {
    [CreateAssetMenu(fileName = nameof(MinigameScriptable), menuName = "DiceTowerScriptables/MinigameDatabase")]
    public class MinigameScriptable : ScriptableObject {
        public MinigameData[] minigameDatas;
        public MinigameRoom[] minigameRooms;

        public MinigameRoom GetMinigameRoom(RoomType _minigameRoomType)
            => minigameRooms
            ?.Where(x => x != null)
            ?.FirstOrDefault(x => x.minigameRoomType == _minigameRoomType);

        public MinigameData GetMinigameData(RoomType _minigameRoomType, MinigameType _minigameType) {
            if (minigameRooms
                ?.FirstOrDefault(x => x.minigameRoomType == _minigameRoomType)?.minigamesTypes
                ?.Any(x => x == _minigameType) ?? false) {
                var minigameRoom = minigameDatas
                    ?.Where(x => x != null)
                    ?.FirstOrDefault(x => x.minigameEnumName == _minigameType.ToString());

                if (minigameRoom == null)
                    Debug.LogWarning($"<color=red>Couldn't get any {nameof(RoomData)} with enum name {_minigameType} in room {_minigameRoomType}</color>");
                return minigameRoom;
            } 
            else { 
                Debug.LogWarning($"<color=red>There aren't any minigameType that match with the searched args</color>");
                return null;
            }
        }

#if UNITY_EDITOR
        [Sirenix.OdinInspector.Button]
        public void GenerateJson() {
            string json = JsonUtility.ToJson(minigameDatas);


            string path = $"{Application.dataPath}/_DiceTower/Jsons/{name}.txt";
            if (File.Exists(path)) {
                File.Delete(path);
            }

            File.WriteAllText(path, json);
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
#endif

        public struct EnumGeneration { public string ID; }
    }
}