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
            public const string GameName = "Dice Tower";

            public static string GetUIObjectID<T>() where T : RoomUIBase
            {
                if (typeof(T) == typeof(CombatRoomUI))
                {
                    return "CombatRoomUIPrefab";
                }

                Debug.Log($"Object ID for type '{typeof(T).Name}' was not found.");

                return null;
            }
        }

        
    }
}
