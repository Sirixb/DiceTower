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
                    public const string BattleMenu = "M_BattleMenu";
                    public const string Combat = "M_Combat";
                    public const string DailyMenu = "M_DailyMenu";
                    public const string StoreMenu = "M_StoreMenu";
                    public const string UpgradeMenu = "M_UpgradeMenu";
                }

                public static class UIClip
                {
                    public const string BigPopupWindow = "UI_BigPopupWindow";
                    public const string Combat_IncreasedDifficulty = "UI_Combat_IncreasedDifficulty";
                    public const string Homepage_PlayButton = "UI_Homepage_PlayButton";
                    public const string SwapScreen = "UI_SwapScreen";
                    public const string Upgrade_UpgradeButton = "UI_Upgrade_UpgradeButton";
                }

                public static class SFXClip
                {
                    public const string BA_ArcherAttack = "SFX_VFX_BA_ArcherAttack";
                    public const string BA_FireElemental1Attack = "SFX_VFX_BA_FireElemental1Attack";
                    public const string BA_FireElemental2Attack = "SFX_VFX_BA_FireElemental2Attack";
                    public const string BA_GoblinAttack = "SFX_VFX_BA_GoblinAttack";
                    public const string BA_MothBossAttack = "SFX_VFX_BA_MothBossAttack";
                    public const string BA_OrcAttack = "SFX_VFX_BA_OrcAttack";
                    public const string BA_OrcBossAttack = "SFX_VFX_BA_OrcBossAttack";
                    public const string BA_PlantAttack = "SFX_VFX_BA_PlantAttack";
                    public const string BA_SlimeAttack = "SFX_VFX_BA_SlimeAttack";
                    public const string BA_SpiderAttack = "SFX_VFX_BA_SpiderAttack";
                    public const string BA_StoneElementalAttack = "SFX_VFX_BA_StoneElementalAttack";
                    public const string BA_WarriorAttack = "SFX_VFX_BA_WarriorAttack";
                    public const string BA_WormAttack = "SFX_VFX_BA_WormAttack";
                    public const string BA_CursedDice = "SFX_VFX_BA_CursedDice";
                    public const string BA_ElectricDice = "SFX_VFX_BA_ElectricDice";
                    public const string BA_FireDice = "SFX_VFX_BA_FireDice";
                    public const string BA_IceDice = "SFX_VFX_BA_IceDice";
                    public const string Combat_DiceAssign = "SFX_VFX_Combat_DiceAssign";
                    public const string Combat_DiceRoll = "SFX_VFX_Combat_DiceRoll";
                    public const string Treasure_NormalReward = "SFX_VFX_Treasure_NormalReward";

                }

                public static class VoClip
                {
                    public const string DragonBossAttack_001 = "VO_DragonBossAttack_001";
                    public const string DragonBossAttack_002 = "VO_DragonBossAttack_002";
                    public const string DragonBossAttack_003 = "VO_DragonBossAttack_003";
                    public const string DragonBossAttack_004 = "VO_DragonBossAttack_004";
                    public const string GoblinAttack_001 = "VO_GoblinAttack_001";
                    public const string GoblinAttack_002 = "VO_GoblinAttack_002";
                    public const string GoblinAttack_003 = "VO_GoblinAttack_003";
                    public const string GoblinAttack_004 = "VO_GoblinAttack_004";
                    public const string GoblinDeath_001 = "VO_GoblinDeath_001";
                    public const string GoblinDeath_002 = "VO_GoblinDeath_002";
                    public const string GoblinDeath_003 = "VO_GoblinDeath_003";
                    public const string GoblinDeath_004 = "VO_GoblinDeath_004";
                    public const string GoblinGetHit_001 = "VO_GoblinGetHit_001";
                    public const string GoblinGetHit_002 = "VO_GoblinGetHit_002";
                    public const string GoblinGetHit_003 = "VO_GoblinGetHit_003";
                    public const string GoblinGetHit_004 = "VO_GoblinGetHit_004";
                    public const string MothBossAttack_001 = "VO_MothBossAttack_001";
                    public const string MothBossAttack_002 = "VO_MothBossAttack_002";
                    public const string MothBossAttack_003 = "VO_MothBossAttack_003";
                    public const string MothBossAttack_004 = "VO_MothBossAttack_004";
                    public const string MothBossDeath_001 = "VO_MothBossDeath_001";
                    public const string MothBossDeath_002 = "VO_MothBossDeath_002";
                    public const string MothBossDeath_003 = "VO_MothBossDeath_003";
                    public const string MothBossDeath_004 = "VO_MothBossDeath_004";
                    public const string MothBossGetHit_001 = "VO_MothBossGetHit_001";
                    public const string MothBossGetHit_002 = "VO_MothBossGetHit_002";
                    public const string MothBossGetHit_003 = "VO_MothBossGetHit_003";
                    public const string MothBossGetHit_004 = "VO_MothBossGetHit_004";
                    public const string OrcAttack_001 = "VO_OrcAttack_001";
                    public const string OrcAttack_002 = "VO_OrcAttack_002";
                    public const string OrcAttack_003 = "VO_OrcAttack_003";
                    public const string OrcAttack_004 = "VO_OrcAttack_004";
                    public const string OrcBossAttack_001 = "VO_OrcBossAttack_001";
                    public const string OrcBossAttack_002 = "VO_OrcBossAttack_002";
                    public const string OrcBossAttack_003 = "VO_OrcBossAttack_003";
                    public const string OrcBossAttack_004 = "VO_OrcBossAttack_004";
                    public const string OrcBossDeath_001 = "VO_OrcBossDeath_001";
                    public const string OrcBossDeath_002 = "VO_OrcBossDeath_002";
                    public const string OrcBossDeath_003 = "VO_OrcBossDeath_003";
                    public const string OrcBossDeath_004 = "VO_OrcBossDeath_004";
                    public const string OrcBossGetHit_001 = "VO_OrcBossGetHit_001";
                    public const string OrcBossGetHit_002 = "VO_OrcBossGetHit_002";
                    public const string OrcBossGetHit_003 = "VO_OrcBossGetHit_003";
                    public const string OrcBossGetHit_004 = "VO_OrcBossGetHit_004";
                    public const string OrcDeath_001 = "VO_OrcDeath_001";
                    public const string OrcDeath_002 = "VO_OrcDeath_002";
                    public const string OrcDeath_003 = "VO_OrcDeath_003";
                    public const string OrcDeath_004 = "VO_OrcDeath_004";
                    public const string OrcGetHit_001 = "VO_OrcGetHit_001";
                    public const string OrcGetHit_002 = "VO_OrcGetHit_002";
                    public const string OrcGetHit_003 = "VO_OrcGetHit_003";
                    public const string OrcGetHit_004 = "VO_OrcGetHit_004";
                    public const string SlimeDeath_001 = "VO_SlimeDeath_001";
                    public const string SlimeDeath_002 = "VO_SlimeDeath_002";
                    public const string SlimeDeath_003 = "VO_SlimeDeath_003";
                    public const string SlimeDeath_004 = "VO_SlimeDeath_004";
                    public const string WarriorAttack_001 = "VO_WarriorAttack_001";
                    public const string WarriorAttack_002 = "VO_WarriorAttack_002";
                    public const string WarriorAttack_003 = "VO_WarriorAttack_003";
                    public const string WarriorAttack_004 = "VO_WarriorAttack_004";
                    public const string WarriorDeath_001 = "VO_WarriorDeath_001";
                    public const string WarriorDeath_002 = "VO_WarriorDeath_002";
                    public const string WarriorDeath_003 = "VO_WarriorDeath_003";
                    public const string WarriorDeath_004 = "VO_WarriorDeath_004";
                    public const string WarriorGetHit_001 = "VO_WarriorGetHit_001";
                    public const string WarriorGetHit_002 = "VO_WarriorGetHit_002";
                    public const string WarriorGetHit_003 = "VO_WarriorGetHit_003";
                    public const string WarriorGetHit_004 = "VO_WarriorGetHit_004";
                    public const string FireElemental1Attack_001 = "VO_FireElemental1Attack_001";
                    public const string FireElemental1Attack_002 = "VO_FireElemental1Attack_002";
                    public const string FireElemental1Attack_003 = "VO_FireElemental1Attack_003";
                    public const string FireElemental1Attack_004 = "VO_FireElemental1Attack_004";
                    public const string FireElemental1Death_001 = "VO_FireElemental1Death_001";
                    public const string FireElemental1Death_002 = "VO_FireElemental1Death_002";
                    public const string FireElemental1Death_003 = "VO_FireElemental1Death_003";
                    public const string FireElemental1Death_004 = "VO_FireElemental1Death_004";
                    public const string FireElemental1GetHit_001 = "VO_FireElemental1GetHit_001";
                    public const string FireElemental1GetHit_002 = "VO_FireElemental1GetHit_002";
                    public const string FireElemental1GetHit_003 = "VO_FireElemental1GetHit_003";
                    public const string FireElemental1GetHit_004 = "VO_FireElemental1GetHit_004";
                    public const string FireElemental2Attack_001 = "VO_FireElemental2Attack_001";
                    public const string FireElemental2Attack_002 = "VO_FireElemental2Attack_002";
                    public const string FireElemental2Attack_003 = "VO_FireElemental2Attack_003";
                    public const string FireElemental2Attack_004 = "VO_FireElemental2Attack_004";
                    public const string FireElemental2Death_001 = "VO_FireElemental2Death_001";
                    public const string FireElemental2Death_002 = "VO_FireElemental2Death_002";
                    public const string FireElemental2Death_003 = "VO_FireElemental2Death_003";
                    public const string FireElemental2Death_004 = "VO_FireElemental2Death_004";
                    public const string FireElemental2GetHit_001 = "VO_FireElemental2GetHit_001";
                    public const string FireElemental2GetHit_002 = "VO_FireElemental2GetHit_002";
                    public const string FireElemental2GetHit_003 = "VO_FireElemental2GetHit_003";
                    public const string FireElemental2GetHit_004 = "VO_FireElemental2GetHit_004";
                    public const string WormDeath_001 = "VO_WormDeath_001";
                    public const string WormDeath_002 = "VO_WormDeath_002";
                    public const string WormDeath_003 = "VO_WormDeath_003";
                    public const string WormDeath_004 = "VO_WormDeath_004";
                    public const string WormGetHit_001 = "VO_WormGetHit_001";
                    public const string WormGetHit_002 = "VO_WormGetHit_002";
                    public const string WormGetHit_003 = "VO_WormGetHit_003";
                    public const string WormGetHit_004 = "VO_WormGetHit_004";


                }
            }
        }
    }
}
