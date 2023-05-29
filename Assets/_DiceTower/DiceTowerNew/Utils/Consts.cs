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
        public const int MaxPlayerLife = 20; 
        public const float WaitToShowBetDoubleScreen = 1f;
        public const float WaitToHideIncreaseBetScreen = 2f;

        public static class IDs
        {
            public class Sprite
            {
                public const string UpgradeIconsContainer = "UpgradeIcons";

                public static string GetRewardSpriteID(RewardInfo rewardInfo)
                {
                    if (rewardInfo is EquipmentReward)
                    {
                       return (rewardInfo as EquipmentReward).Type.ToString();
                    }
                    else if (rewardInfo is CurrencyReward)
                    {
                        return (rewardInfo as CurrencyReward).Type.ToString();
                    }
                    else
                    {
                        Debug.LogError("Cannot find Sprite ID for reward");
                    }

                    return null;
                }
            }

            public const int StartingPlayerLife = 10;
            public const int StartingPlayerCoins = 12;

            public const string GameName = "Dice Tower";
            public const string PlayerDieAssetBundleID = "Dice_Player";
            public const string
                GoblinEnemyAssetBundleID = "Goblin_2D",
                WarriorFront2DAssetBundleID = "WarriorFront_2D",
                WarriorFrontUIAssetBundleID = "WarriorFront_UI",
                WarriorBack2DAssetBundleID = "WarriorBack_2D",
                WarriorBackUIAssetBundleID = "WarriorBack_UI";

            // TODO: use scriptable to link sprites instead constants
            public const string
                CoinAssetBundleID = "8";

            public const string EquipmentData = "EquipmentData";
            public const int MaxEquipmentUpgradeLevel = 8;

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
                if (typeof(T) == typeof(PVPRoomUI))
                {
                    return "PVPRoomUIPrefab";
                }

                Debug.Log($"Object ID for type '{typeof(T).Name}' was not found.");

                return null;
            }

            public static string GetHumanEnemyAssetBundleID(HeroType heroType) 
            {
                switch (heroType) {
                    case HeroType.Warrior:
                        return WarriorFront2DAssetBundleID;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(heroType), heroType, null);
                }
            }
        }


    }
}
