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
                public const int MaxAudioSourcesPerGroup = 10;

                public static class Container
                {
                    public const string SFXContainer = "Audio_SFX_VFX";
                    public const string VOContainer = "Audio_VO";
                }

                public static class SFXClip
                {
                    public const string ArcherAttack = "SFX_VFX_BA_ArcherAttack";
                    public const string FireElemental1Attack = "SFX_VFX_BA_FireElemental1Attack";
                    public const string FireElemental2Attack = "SFX_VFX_BA_FireElemental2Attack";
                    public const string GoblinAttack = "SFX_VFX_BA_GoblinAttack";
                    public const string MothBossAttack = "SFX_VFX_BA_MothBossAttack";
                    public const string OrcAttack = "SFX_VFX_BA_OrcAttack";
                    public const string OrcBossAttack = "SFX_VFX_BA_OrcBossAttack";
                    public const string PlantAttack = "SFX_VFX_BA_PlantAttack";
                    public const string SlimeAttack = "SFX_VFX_BA_SlimeAttack";
                    public const string SpiderAttack = "SFX_VFX_BA_SpiderAttack";
                    public const string StoneElementalAttack = "SFX_VFX_BA_StoneElementalAttack";
                    public const string WarriorAttack = "SFX_VFX_BA_WarriorAttack";
                    public const string WormAttack = "SFX_VFX_BA_WormAttack";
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

                }
            }
        }
    }
}
