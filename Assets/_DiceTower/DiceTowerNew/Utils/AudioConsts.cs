using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public static partial class Consts
    {
        public static partial class IDs
        {
            public static class Audio
            {
                public const string SfxCode = "SFX";
                public const string VoCode = "VO";
                public const string UICode = "UI";
                public const string MusicCode = "M";
                
                public const int MaxAudioSourcesPerGroup = 10;

                public static class Container
                {
                    public const string SFXContainer = "Audio_SFX_VFX";
                    public const string VOContainer = "Audio_VO";
                    public const string UIContainer = "Audio_UI";
                    public const string MusicContainer = "Audio_Music";
                }

                public static class MusicClip
                {
                    public const string M_BattleMenu = "M_BattleMenu";
                    public const string M_BossCombatRoom = "M_BossCombatRoom";
                    public const string M_Combat = "M_Combat";
                    public const string M_Combat_Tower2 = "M_Combat_Tower2";
                    public const string M_Combat_Tower3 = "M_Combat_Tower3";
                    public const string M_DailyMenu = "M_DailyMenu";
                    public const string M_StoreMenu = "M_StoreMenu";
                    public const string M_UpgradeMenu = "M_UpgradeMenu";

                    public const string MX_Stinger_WinRun = "MX_Stinger_WinRun";
                    public const string MX_Stinger_LoseRun = "MX_Stinger_LoseRun";
                }
                
                public static class UIClip
                {
                    public const string UI_BasicTap = "UI_BasicTap";
                    public const string UI_Combat_RollButton = "UI_Combat_RollButton";
                    public const string UI_MenuClick = "UI_MenuClick";
                    public const string UI_NextDialogue = "UI_NextDialogue";
                    public const string UI_NPC_Select = "UI_NPC_Select";
                    public const string UI_NPC_WindowEvent = "UI_NPC_WindowEvent";
                    public const string UI_PopupWindow = "UI_PopupWindow";
                    public const string UI_Roulette_Start_01 = "UI_Roulette_Start_01";
                    public const string UI_Roulette_OpenRoom_01 = "UI_Roulette_OpenRoom_01";
                    public const string BigPopupWindow = "UI_BigPopupWindow";
                    public const string Combat_IncreasedDifficulty = "UI_Combat_IncreasedDifficulty";
                    public const string Homepage_PlayButton = "UI_Homepage_PlayButton";
                    public const string SwapScreen = "UI_SwapScreen";
                    public const string Upgrade_UpgradeButton = "UI_Upgrade_UpgradeButton";
                    public const string UI_Combat_Miss = "UI_Combat_Miss";
                    public const string UI_DiscardButton = "UI_DiscardButton";
                    public const string UI_StealButton = "UI_StealButton";
                    public const string UI_Upgrade_UpgradeTab = "UI_Upgrade_UpgradeTab";
                    public const string UI_RoomCompletedLoss = "UI_RoomCompletedLoss";
                    public const string UI_CouldntSteal = "UI_CouldntSteal";
                }

                public static class SFXClip
                {
                    public const string SFX_VFX_BA_ArcherAttack = "SFX_VFX_BA_ArcherAttack";
                    public const string SFX_VFX_BA_CharacterAttackVFX = "SFX_VFX_BA_CharacterAttackVFX";
                    public const string SFX_VFX_BA_DeathEnemiesVFX = "SFX_VFX_BA_DeathEnemiesVFX";
                    public const string SFX_VFX_BA_EnemiesAttackVFX = "SFX_VFX_BA_EnemiesAttackVFX";
                    public const string SFX_VFX_BA_FireElemental1Attack = "SFX_VFX_BA_FireElemental1Attack";
                    public const string SFX_VFX_BA_FireElemental2Attack = "SFX_VFX_BA_FireElemental2Attack";
                    public const string SFX_VFX_BA_FireElementalesAttackVFX = "SFX_VFX_BA_FireElementalesAttackVFX";
                    public const string SFX_VFX_BA_GoblinAttack = "SFX_VFX_BA_GoblinAttack";
                    public const string SFX_VFX_BA_MothBossAttack = "SFX_VFX_BA_MothBossAttack";
                    public const string SFX_VFX_BA_OrcAttack = "SFX_VFX_BA_OrcAttack";
                    public const string SFX_VFX_BA_OrcBossAttack = "SFX_VFX_BA_OrcBossAttack";
                    public const string SFX_VFX_BA_PlantAttack = "SFX_VFX_BA_PlantAttack";
                    public const string SFX_VFX_BA_PoisonDice = "SFX_VFX_BA_PoisonDice";
                    public const string SFX_VFX_BA_SlimeAttack = "SFX_VFX_BA_SlimeAttack";
                    public const string SFX_VFX_BA_SlimeAttackVFX = "SFX_VFX_BA_SlimeAttackVFX";
                    public const string SFX_VFX_BA_SpiderAttackVFX = "SFX_VFX_BA_SpiderAttackVFX";
                    public const string SFX_VFX_BA_SpiderAttack = "SFX_VFX_BA_SpiderAttack";
                    public const string SFX_VFX_BA_StoneElementalAttack = "SFX_VFX_BA_StoneElementalAttack";
                    public const string SFX_VFX_BA_WarriorAttack = "SFX_VFX_BA_WarriorAttack";
                    public const string SFX_VFX_BA_WormAttack = "SFX_VFX_BA_WormAttack";
                    public const string SFX_VFX_BA_CursedDice = "SFX_VFX_BA_CursedDice";
                    public const string SFX_VFX_BA_ElectricDice = "SFX_VFX_BA_ElectricDice";
                    public const string SFX_VFX_BA_FireDice = "SFX_VFX_BA_FireDice";
                    public const string SFX_VFX_BA_IceDice = "SFX_VFX_BA_IceDice";
                    public const string SFX_VFX_Combat_DiceAssign = "SFX_VFX_Combat_DiceAssign";
                    public const string SFX_VFX_Combat_DiceRoll = "SFX_VFX_Combat_DiceRoll";
                    public const string SFX_VFX_Combat_DiceEffect = "SFX_VFX_Combat_DiceEffect";
                    public const string SFX_VFX_Combat_DiceEffectVFX = "SFX_VFX_Combat_DiceEffectVFX";
                    public const string SFX_VFX_Combat_EnemyDiceRoll = "SFX_VFX_Combat_EnemyDiceRoll";
                    public const string SFX_VFX_Treasure_NormalReward = "SFX_VFX_Treasure_NormalReward";
                    public const string SFX_Roulette_ClicRotation_01 = "SFX_Roulette_ClicRotation_01";
                    public const string SFX_VFX_NPC_Clock = "SFX_VFX_NPC_Clock";
                    public const string SFX_VFX_NPC_Count_001 = "SFX_VFX_NPC_Count_001";
                    public const string SFX_VFX_NPC_Count_002 = "SFX_VFX_NPC_Count_002";
                    public const string SFX_VFX_NPC_Count_003 = "SFX_VFX_NPC_Count_003";
                    public const string SFX_VFX_Treasure_BigReward = "SFX_VFX_Treasure_BigReward";
                    public const string SFX_VFX_Combat_DiceRearrange = "SFX_VFX_Combat_DiceRearrange";
                    public const string SFX_VFX_Treasure_EquipmentReward = "SFX_VFX_Treasure_EquipmentReward";
                    public const string SFX_VFX_GoldenAura_01 = "SFX_VFX_GoldenAura_01";

                }

                public static class VoClip
                {
                    public const string VO_DragonBossAttack_001 = "VO_DragonBossAttack_001";
                    public const string VO_DragonBossAttack_002 = "VO_DragonBossAttack_002";
                    public const string VO_DragonBossAttack_003 = "VO_DragonBossAttack_003";
                    public const string VO_DragonBossAttack_004 = "VO_DragonBossAttack_004";
                    public const string VO_DragonBossDeath_001 = "VO_DragonBossDeath_001";
                    public const string VO_DragonBossDeath_002 = "VO_DragonBossDeath_002";
                    public const string VO_DragonBossDeath_003 = "VO_DragonBossDeath_003";
                    public const string VO_DragonBossDeath_004 = "VO_DragonBossDeath_004";
                    public const string VO_DragonBossGetHit_001 = "VO_DragonBossGetHit_001";
                    public const string VO_DragonBossGetHit_002 = "VO_DragonBossGetHit_002";
                    public const string VO_DragonBossGetHit_003 = "VO_DragonBossGetHit_003";
                    public const string VO_DragonBossGetHit_004 = "VO_DragonBossGetHit_004";
                    public const string VO_FireElemental1Attack_001 = "VO_FireElemental1Attack_001";
                    public const string VO_FireElemental1Attack_002 = "VO_FireElemental1Attack_002";
                    public const string VO_FireElemental1Attack_003 = "VO_FireElemental1Attack_003";
                    public const string VO_FireElemental1Attack_004 = "VO_FireElemental1Attack_004";
                    public const string VO_FireElemental1Death_001 = "VO_FireElemental1Death_001";
                    public const string VO_FireElemental1Death_002 = "VO_FireElemental1Death_002";
                    public const string VO_FireElemental1Death_003 = "VO_FireElemental1Death_003";
                    public const string VO_FireElemental1Death_004 = "VO_FireElemental1Death_004";
                    public const string VO_FireElemental1GetHit_001 = "VO_FireElemental1GetHit_001";
                    public const string VO_FireElemental1GetHit_002 = "VO_FireElemental1GetHit_002";
                    public const string VO_FireElemental1GetHit_003 = "VO_FireElemental1GetHit_003";
                    public const string VO_FireElemental1GetHit_004 = "VO_FireElemental1GetHit_004";
                    public const string VO_FireElemental2Attack_001 = "VO_FireElemental2Attack_001";
                    public const string VO_FireElemental2Attack_002 = "VO_FireElemental2Attack_002";
                    public const string VO_FireElemental2Attack_003 = "VO_FireElemental2Attack_003";
                    public const string VO_FireElemental2Attack_004 = "VO_FireElemental2Attack_004";
                    public const string VO_FireElemental2Death_001 = "VO_FireElemental2Death_001";
                    public const string VO_FireElemental2Death_002 = "VO_FireElemental2Death_002";
                    public const string VO_FireElemental2Death_003 = "VO_FireElemental2Death_003";
                    public const string VO_FireElemental2Death_004 = "VO_FireElemental2Death_004";
                    public const string VO_FireElemental2GetHit_001 = "VO_FireElemental2GetHit_001";
                    public const string VO_FireElemental2GetHit_002 = "VO_FireElemental2GetHit_002";
                    public const string VO_FireElemental2GetHit_003 = "VO_FireElemental2GetHit_003";
                    public const string VO_FireElemental2GetHit_004 = "VO_FireElemental2GetHit_004";
                    public const string VO_GoblinAttack_001 = "VO_GoblinAttack_001";
                    public const string VO_GoblinAttack_002 = "VO_GoblinAttack_002";
                    public const string VO_GoblinAttack_003 = "VO_GoblinAttack_003";
                    public const string VO_GoblinAttack_004 = "VO_GoblinAttack_004";
                    public const string VO_GoblinDeath_001 = "VO_GoblinDeath_001";
                    public const string VO_GoblinDeath_002 = "VO_GoblinDeath_002";
                    public const string VO_GoblinDeath_003 = "VO_GoblinDeath_003";
                    public const string VO_GoblinDeath_004 = "VO_GoblinDeath_004";
                    public const string VO_GoblinGetHit_001 = "VO_GoblinGetHit_001";
                    public const string VO_GoblinGetHit_002 = "VO_GoblinGetHit_002";
                    public const string VO_GoblinGetHit_003 = "VO_GoblinGetHit_003";
                    public const string VO_GoblinGetHit_004 = "VO_GoblinGetHit_004";
                    public const string VO_HydraAttack_001 = "VO_HydraAttack_001";
                    public const string VO_HydraAttack_002 = "VO_HydraAttack_002";
                    public const string VO_HydraAttack_003 = "VO_HydraAttack_003";
                    public const string VO_HydraAttack_004 = "VO_HydraAttack_004";
                    public const string VO_HydraDeath_001 = "VO_HydraDeath_001";
                    public const string VO_HydraDeath_002 = "VO_HydraDeath_002";
                    public const string VO_HydraDeath_003 = "VO_HydraDeath_003";
                    public const string VO_HydraDeath_004 = "VO_HydraDeath_004";
                    public const string VO_HydraGetHit_001 = "VO_HydraGetHit_001";
                    public const string VO_HydraGetHit_002 = "VO_HydraGetHit_002";
                    public const string VO_HydraGetHit_003 = "VO_HydraGetHit_003";
                    public const string VO_HydraGetHit_004 = "VO_HydraGetHit_004";
                    public const string VO_MonkAngry_001 = "VO_MonkAngry_001";
                    public const string VO_MonkAngry_002 = "VO_MonkAngry_002";
                    public const string VO_MonkAngry_003 = "VO_MonkAngry_003";
                    public const string VO_MonkHappy_001 = "VO_MonkHappy_001";
                    public const string VO_MonkHappy_002 = "VO_MonkHappy_002";
                    public const string VO_MonkHappy_003 = "VO_MonkHappy_003";
                    public const string VO_MothBossAttack_001 = "VO_MothBossAttack_001";
                    public const string VO_MothBossAttack_002 = "VO_MothBossAttack_002";
                    public const string VO_MothBossAttack_003 = "VO_MothBossAttack_003";
                    public const string VO_MothBossAttack_004 = "VO_MothBossAttack_004";
                    public const string VO_MothBossDeath_001 = "VO_MothBossDeath_001";
                    public const string VO_MothBossDeath_002 = "VO_MothBossDeath_002";
                    public const string VO_MothBossDeath_003 = "VO_MothBossDeath_003";
                    public const string VO_MothBossDeath_004 = "VO_MothBossDeath_004";
                    public const string VO_MothBossGetHit_001 = "VO_MothBossGetHit_001";
                    public const string VO_MothBossGetHit_002 = "VO_MothBossGetHit_002";
                    public const string VO_MothBossGetHit_003 = "VO_MothBossGetHit_003";
                    public const string VO_MothBossGetHit_004 = "VO_MothBossGetHit_004";
                    public const string VO_OrcAttack_001 = "VO_OrcAttack_001";
                    public const string VO_OrcAttack_002 = "VO_OrcAttack_002";
                    public const string VO_OrcAttack_003 = "VO_OrcAttack_003";
                    public const string VO_OrcAttack_004 = "VO_OrcAttack_004";
                    public const string VO_OrcDeath_001 = "VO_OrcDeath_001";
                    public const string VO_OrcDeath_002 = "VO_OrcDeath_002";
                    public const string VO_OrcDeath_003 = "VO_OrcDeath_003";
                    public const string VO_OrcDeath_004 = "VO_OrcDeath_004";
                    public const string VO_OrcGetHit_001 = "VO_OrcGetHit_001";
                    public const string VO_OrcGetHit_002 = "VO_OrcGetHit_002";
                    public const string VO_OrcGetHit_003 = "VO_OrcGetHit_003";
                    public const string VO_OrcGetHit_004 = "VO_OrcGetHit_004";
                    public const string VO_OrcBossAttack_001 = "VO_OrcBossAttack_001";
                    public const string VO_OrcBossAttack_002 = "VO_OrcBossAttack_002";
                    public const string VO_OrcBossAttack_003 = "VO_OrcBossAttack_003";
                    public const string VO_OrcBossAttack_004 = "VO_OrcBossAttack_004";
                    public const string VO_OrcBossDeath_001 = "VO_OrcBossDeath_001";
                    public const string VO_OrcBossDeath_002 = "VO_OrcBossDeath_002";
                    public const string VO_OrcBossDeath_003 = "VO_OrcBossDeath_003";
                    public const string VO_OrcBossDeath_004 = "VO_OrcBossDeath_004";
                    public const string VO_OrcBossGetHit_001 = "VO_OrcBossGetHit_001";
                    public const string VO_OrcBossGetHit_002 = "VO_OrcBossGetHit_002";
                    public const string VO_OrcBossGetHit_003 = "VO_OrcBossGetHit_003";
                    public const string VO_OrcBossGetHit_004 = "VO_OrcBossGetHit_004";
                    public const string VO_PlantAttack_001 = "VO_PlantAttack_001";
                    public const string VO_PlantAttack_002 = "VO_PlantAttack_002";
                    public const string VO_PlantAttack_003 = "VO_PlantAttack_003";
                    public const string VO_PlantAttack_004 = "VO_PlantAttack_004";
                    public const string VO_PlantDeath_001 = "VO_PlantDeath_001";
                    public const string VO_PlantDeath_002 = "VO_PlantDeath_002";
                    public const string VO_PlantDeath_003 = "VO_PlantDeath_003";
                    public const string VO_PlantDeath_004 = "VO_PlantDeath_004";
                    public const string VO_PlantGetHit_001 = "VO_PlantGetHit_001";
                    public const string VO_PlantGetHit_002 = "VO_PlantGetHit_002";
                    public const string VO_PlantGetHit_003 = "VO_PlantGetHit_003";
                    public const string VO_PlantGetHit_004 = "VO_PlantGetHit_004";
                    public const string VO_PrincessAngry_001 = "VO_PrincessAngry_001";
                    public const string VO_PrincessAngry_002 = "VO_PrincessAngry_002";
                    public const string VO_PrincessAngry_003 = "VO_PrincessAngry_003";
                    public const string VO_PrincessHappy_001 = "VO_PrincessHappy_001";
                    public const string VO_PrincessHappy_002 = "VO_PrincessHappy_002";
                    public const string VO_PrincessHappy_003 = "VO_PrincessHappy_003";
                    public const string VO_SlimetAttack_001 = "VO_SlimetAttack_001";
                    public const string VO_SlimetAttack_002 = "VO_SlimetAttack_002";
                    public const string VO_SlimetAttack_003 = "VO_SlimetAttack_003";
                    public const string VO_SlimetAttack_004 = "VO_SlimetAttack_004";
                    public const string VO_SlimeDeath_001 = "VO_SlimeDeath_001";
                    public const string VO_SlimeDeath_002 = "VO_SlimeDeath_002";
                    public const string VO_SlimeDeath_003 = "VO_SlimeDeath_003";
                    public const string VO_SlimeDeath_004 = "VO_SlimeDeath_004";
                    public const string VO_SlimeGetHit_001 = "VO_SlimeGetHit_001";
                    public const string VO_SlimeGetHit_002 = "VO_SlimeGetHit_002";
                    public const string VO_SlimeGetHit_003 = "VO_SlimeGetHit_003";
                    public const string VO_SlimeGetHit_004 = "VO_SlimeGetHit_004";
                    public const string VO_SpiderAttack_001 = "VO_SpiderAttack_001";
                    public const string VO_SpiderAttack_002 = "VO_SpiderAttack_002";
                    public const string VO_SpiderAttack_003 = "VO_SpiderAttack_003";
                    public const string VO_SpiderAttack_004 = "VO_SpiderAttack_004";
                    public const string VO_SpiderDeath_001 = "VO_SpiderDeath_001";
                    public const string VO_SpiderDeath_002 = "VO_SpiderDeath_002";
                    public const string VO_SpiderDeath_003 = "VO_SpiderDeath_003";
                    public const string VO_SpiderDeath_004 = "VO_SpiderDeath_004";
                    public const string VO_SpiderGetHit_001 = "VO_SpiderGetHit_001";
                    public const string VO_SpiderGetHit_002 = "VO_SpiderGetHit_002";
                    public const string VO_SpiderGetHit_003 = "VO_SpiderGetHit_003";
                    public const string VO_SpiderGetHit_004 = "VO_SpiderGetHit_004";
                    public const string VO_GolemAttack_001 = "VO_GolemAttack_001";
                    public const string VO_GolemAttack_002 = "VO_GolemAttack_002";
                    public const string VO_GolemAttack_003 = "VO_GolemAttack_003";
                    public const string VO_GolemAttack_004 = "VO_GolemAttack_004";
                    public const string VO_GolemDeath_001 = "VO_GolemDeath_001";
                    public const string VO_GolemDeath_002 = "VO_GolemDeath_002";
                    public const string VO_GolemDeath_003 = "VO_GolemDeath_003";
                    public const string VO_GolemDeath_004 = "VO_GolemDeath_004";
                    public const string VO_GolemGetHit_001 = "VO_GolemGetHit_001";
                    public const string VO_GolemGetHit_002 = "VO_GolemGetHit_002";
                    public const string VO_GolemGetHit_003 = "VO_GolemGetHit_003";
                    public const string VO_GolemGetHit_004 = "VO_GolemGetHit_004";
                    public const string VO_WarriorAttack_001 = "VO_WarriorAttack_001";
                    public const string VO_WarriorAttack_002 = "VO_WarriorAttack_002";
                    public const string VO_WarriorAttack_003 = "VO_WarriorAttack_003";
                    public const string VO_WarriorAttack_004 = "VO_WarriorAttack_004";
                    public const string VO_WarriorDeath_001 = "VO_WarriorDeath_001";
                    public const string VO_WarriorDeath_002 = "VO_WarriorDeath_002";
                    public const string VO_WarriorDeath_003 = "VO_WarriorDeath_003";
                    public const string VO_WarriorDeath_004 = "VO_WarriorDeath_004";
                    public const string VO_WarriorGetHit_001 = "VO_WarriorGetHit_001";
                    public const string VO_WarriorGetHit_002 = "VO_WarriorGetHit_002";
                    public const string VO_WarriorGetHit_003 = "VO_WarriorGetHit_003";
                    public const string VO_WarriorGetHit_004 = "VO_WarriorGetHit_004";
                    public const string VO_WormAttack_001 = "VO_WormAttack_001";
                    public const string VO_WormAttack_002 = "VO_WormAttack_002";
                    public const string VO_WormAttack_003 = "VO_WormAttack_003";
                    public const string VO_WormAttack_004 = "VO_WormAttack_004";
                    public const string VO_WormDeath_001 = "VO_WormDeath_001";
                    public const string VO_WormDeath_002 = "VO_WormDeath_002";
                    public const string VO_WormDeath_003 = "VO_WormDeath_003";
                    public const string VO_WormDeath_004 = "VO_WormDeath_004";
                    public const string VO_WormGetHit_001 = "VO_WormGetHit_001";
                    public const string VO_WormGetHit_002 = "VO_WormGetHit_002";
                    public const string VO_WormGetHit_003 = "VO_WormGetHit_003";
                    public const string VO_WormGetHit_004 = "VO_WormGetHit_004";
                }
            }
        }
    }
}
