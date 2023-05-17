using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>Contains all the constants used in Dice Tower.</summary>
    public static class Consts
    {
        public const int MaxPlayerLife = 20; public const int WaitToShowBetDoubleScreen = 3;

        public static class IDs
        {
            public class Sprite
            {
                public const string UpgradeIconsContainer = "UpgradeIcons";
            }

            public const int StartingPlayerLife = 10;
            public const int StartingPlayerCoins = 12;

            public const string GameName = "Dice Tower"; 
            public const string GoblinEnemyAssetBundleID = "GoblinNew";
            public const string WarriorAssetBundleID = "Warrior";


            public static string GetUIObjectID<T>() where T : RoomUIBase
            {
                if (typeof(T) == typeof(CombatRoomUI))
                {
                    return "CombatRoomUIPrefab";
                }
                if (typeof(T) == typeof(TreasureRoomUI))
                {
                    return "TreasureRoomUI";
                }

                Debug.Log($"Object ID for type '{typeof(T).Name}' was not found.");

                return null;
            }
        }


    }
}
