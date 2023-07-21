using System;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>Contains all the constants used in Dice Tower.</summary>
    public partial class Consts
    {
        public const bool IsAutobattleOn = true;
        public const bool IsAutoThrownDiceOn = false;
        public const int MaxPlayerLife = 20;
        public const int MaxEquipmentUpgradeLevel = 8;
        public const float WaitToShowBetDoubleScreen = 1f;
        public const float WaitToHideIncreaseBetScreen = 2f;
        public const float WaitToShowStealDie = 1f;
        public const float WaitToShowMergeDie = 1f;
        public const float WaitToShowStealFailButEscape = 2f;
        public const float WaitToShowStealcaught = 2f;
        public const float WaitToShowNPCDialogue = 2f;
        public const float WaitToShowRPSHand = 2f;
        public const float WaitToAbleEnemyInteract = 0.25f;
        public const float WaitToAbleDialogueButtonInteract = 0.75f;
        public const float WaitToShowDialogue = 1f;

        // Values used to modificate its Z position to control the order of rendering (for 3D objects)
        public const int DieDepth = 200;
        public const int EnemyDepth = 300;
        public const int BackgroundDepth = 400;

        public partial class IDs
        {
            public class Sprite
            {
                public const string RewardIconsContainer = "RewardIcons";

                public static string GetRewardSpriteID(RewardInfo rewardInfo, int amount = 1)
                {
                    if (rewardInfo is EquipmentReward)
                    {
                        var equipmentReward = (rewardInfo as EquipmentReward);

                        UnityEngine.Debug.Log("Value: " + equipmentReward.Value);

                        return Utils.GetEquipmentIconName(equipmentReward.Type, equipmentReward.Value);
                    }
                    else if (rewardInfo is CurrencyReward)
                    {
                        if(amount > 10)
                        {
                            return (rewardInfo as CurrencyReward).Type.ToString() + "_Big";
                        }
                        else
                        {
                            return (rewardInfo as CurrencyReward).Type.ToString();
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("Cannot find Sprite ID for reward");
                    }

                    return null;
                }

                public static string GetRewardSpriteID(RewardType rewardType, AbstractEnum typeInfo, AbstractEnum value, int amount = 1)
                {
                    if (rewardType == RewardType.Equipment)
                    {
                        return Utils.GetEquipmentIconName((EquipmentType)typeInfo.EnumValue, value);
                    }
                    else if (rewardType == RewardType.Currency)
                    {
                        if (amount >= 10)
                        {
                            return value.Name.ToString() + "_Big";
                        }
                        else
                        {
                            return value.Name.ToString();
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("Cannot find Sprite ID for reward");
                    }

                    return null;
                }
            }

            public const int StartingPlayerLife = 10;
            public const int StartingPlayerCoins = 12;

            public const string GameName = "Dice Tower";
            public const string PlayerDieAssetBundleID = "Dice_Player";
            public const string EnemyDieAssetBundleID = "Dice_Enemy";

            // Heroes Front
            public const string
                WarriorPlayerFrontUIAssetBundleID = "WarriorFront_UI_Player";

            // Heroes Back
            public const string
                WarriorPlayerBackUIAssetBundleID = "WarriorBack_UI_Player";

            // Human Enemies
            public const string
                WarriorEnemyFrontUIAssetBundleID = "WarriorFront_UI_Enemy",
                WarriorEnemyFront2DAssetBundleID = "WarriorFront_2D_Enemy";

            // Non-Human Enemies
            public const string
               GoblinEnemy2DAssetBundleID = "Goblin_2D";

            public const string
               GoblinEnemyArcher2DAssetBundleID = "GoblinArcher_2D";

            public const string
               OrcEnemy2DAssetBundleID = "Orc_2D";

            // NPCs
            public const string
               MonkUIAssetBundleID = "TheLostMonk_UI",
               PrincessUIAssetBundleID = "TheBratPrincess_UI";

            public const string WarlockBossEnemy2DAssetBundleID = "WarlockBoss_2D";

            // TODO: use scriptable to link sprites instead constants
            public const string
                CoinAssetBundleID = "8";

            public const string EquipmentData = "EquipmentData";

            public static string GetUIObjectID<T>() where T : RoomUIBase
            {
                if (typeof(T) == typeof(CombatRoomUI))
                {
                    return "CombatRoomUIPrefab";
                }
                else if (typeof(T) == typeof(TreasureRoomUI))
                {
                    return "TreasureRoomUI";
                }
                else if (typeof(T) == typeof(PVPRoomUI))
                {
                    return "PVPRoomUIPrefab";
                }
                else if (typeof(T) == typeof(BossRoomUI))
                {
                    return "BossRoomUIPrefab";
                }
                else if (typeof(T) == typeof(NPCRoomUI))
                {
                    return "NPCRoomUIPrefab";
                }

                UnityEngine.Debug.Log($"Object ID for type '{typeof(T).Name}' was not found.");

                return null;
            }



            public static string GetHeroUIAssetBundleID(HeroType heroType)
            {
                switch (heroType)
                {
                    case HeroType.Warrior:
                        return WarriorPlayerFrontUIAssetBundleID;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(heroType), heroType, null);
                }
            }
            
            public static string GetHeroBackUIAssetBundleID(HeroType heroType)
            {
                switch (heroType)
                {
                    case HeroType.Warrior:
                        return WarriorPlayerBackUIAssetBundleID;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(heroType), heroType, null);
                }
            }

            public static string GetHumanEnemyUIAssetBundleID(HeroType heroType)
            {
                switch (heroType)
                {
                    case HeroType.Warrior:
                        return WarriorEnemyFrontUIAssetBundleID;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(heroType), heroType, null);
                }
            }

            public static string GetHumanEnemy2DAssetBundleID(HeroType heroType)
            {
                switch (heroType)
                {
                    case HeroType.Warrior:
                        return WarriorEnemyFront2DAssetBundleID;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(heroType), heroType, null);
                }
            }

            public static string GetNonHumanEnemy2DAssetBundleID(EnemyRaceType enemyRaceType)
            {
                switch (enemyRaceType)
                {
                    case EnemyRaceType.Goblin:
                        return GoblinEnemy2DAssetBundleID;
                    case EnemyRaceType.GoblinArcher:
                        return GoblinEnemyArcher2DAssetBundleID;
                    case EnemyRaceType.Orc:
                        return OrcEnemy2DAssetBundleID;
                    case EnemyRaceType.WarlockBoss:
                        return WarlockBossEnemy2DAssetBundleID;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(enemyRaceType), enemyRaceType, null);
                }
            }
            
            public static string GetNPCAssetBundleID(NPCType npcType)
            {
                switch (npcType)
                {
                    case NPCType.Monk:
                        return MonkUIAssetBundleID;
                    case NPCType.Princess:
                        return PrincessUIAssetBundleID;
                    case NPCType.None or _:
                        throw new ArgumentOutOfRangeException(nameof(npcType), npcType, null);
                }
            }
        }

        public static partial class DieAngles 
        {
            public static readonly Vector3[] WorldDieAngles = 
            {
                new Vector3(0, 180, 0),
                new Vector3(0, 90, 90),
                new Vector3(90, 0, 90),
                new Vector3(90, 90, 0),
                new Vector3(270, 0, 0),
                new Vector3(0, 0, 270)
            };
            
            public static readonly Vector3[] CameraUpDieAngles = 
            {
                new Vector3(270, 0, 0),
                new Vector3(-180, 90, 0),
                new Vector3(0, 0, -90),
                new Vector3(0, 0, 90),
                new Vector3(0, 180, 0),
                new Vector3(90, 270, 0)
            };
        }

        public static class VFX
        {
            public const string VFXContainer = "VFX_List";

            public static class IDs
            {
                public const string Basic_Enemies_Attack = "Basic_Enemies_Attack";
                public const string Bright_Rulette = "Bright_Rulette";
                public const string Buff_Dice = "Buff_Dice";
                public const string Character_Attack = "Character_Attack";
                public const string ChestVFX = "ChestVFX";
                public const string ClickButtom = "ClickButtom";
                public const string Coin_Bright = "Coin_Bright";
                public const string Coins = "Coins";
                public const string CurseDice = "CurseDice";
                public const string DeadEnemies = "DeadEnemies";
                public const string Debuff_Dice = "Debuff_Dice";
                public const string ElectricDice = "ElectricDice";
                public const string Fire_AmbientTower = "Fire_AmbientTower";
                public const string Fire_Attack = "Fire_Attack";
                public const string FireDice = "FireDice";
                public const string IceDice = "IceDice";
                public const string Impact_Dice = "Impact_Dice";
                public const string InsectAttack = "InsectAttack";
                public const string Slime_Attack = "Slime_Attack";
                public const string Squareglow = "Squareglow";
                public const string Tower_Ambient_Ember = "Tower_Ambient_Ember";
                public const string Tower_Ambient_BlueEnergy = "Tower_Ambient_BlueEnergy";
                public const string Tower_Ambient_Leaf = "Tower_Ambient_Leaf";
                public const string Upgrade = "Upgrade";
                public const string Venom_Dice = "Venom_Dice";
                public const string Bright2 = "Bright2";
                public const string Crater = "Crater";
                public const string Embers = "Embers";
                public const string Flames = "Flames";
                public const string Knife_hit = "Knife_hit";
                public const string LightningSide2 = "LightningSide2";
                public const string Meteor_hit2 = "Meteor_hit2";
                public const string Rays = "Rays";
                public const string ShockWave = "ShockWave";
                public const string Slash_Enemy = "Slash_Enemy";
                public const string VenomGround = "VenomGround";
                public const string WaveFire = "WaveFire";
                public const string Tower_Default_Effect = "Tower_Default_Effect";



                public static string GetTowerEffectID(int index)
                {
                    switch (index)
                    {
                        case 0:
                            return Tower_Ambient_Leaf;
                        case 1:
                            return Tower_Ambient_BlueEnergy;
                        case 2:
                            return Tower_Ambient_Ember;
                       default:
                            return Tower_Default_Effect;
                    }
                }

                public static string GetEffectID(Effect effect)
                {
                    switch (effect)
                    {
                        case Effect.None:
                            return Impact_Dice;
                        case Effect.Electricity:
                            return ElectricDice;
                        case Effect.Curse:
                            return CurseDice;
                        case Effect.Fire:
                            return FireDice;
                        case Effect.Poison:
                            return Venom_Dice;
                        case Effect.Ice:
                            return IceDice; 
                        default:
                            return Impact_Dice;
                    }
                }

                public static float GetEffectSizeID(Effect effect)
                {
                    switch (effect)
                    {
                        case Effect.None:
                            return 3;
                        case Effect.Electricity:
                            return 3;
                        case Effect.Curse:
                            return 3;
                        case Effect.Fire:
                            return 1;
                        case Effect.Poison:
                            return 3;
                        case Effect.Ice:
                            return 2;
                        default:
                            return 3;
                    }
                }

            }
        }
    }
}
