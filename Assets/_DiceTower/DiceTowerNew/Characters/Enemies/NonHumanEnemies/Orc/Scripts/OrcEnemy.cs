using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class OrcEnemy : NonHumanEnemy
    {
        protected override void Init(EnemyBaseData data)
        {
            int id = PlayerPrefs.GetInt("Dungeon", 0);
            if (id == 0)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_OrcAttack_001,
                                                                Consts.IDs.Audio.VoClip.VO_OrcAttack_002,
                                                                Consts.IDs.Audio.VoClip.VO_OrcAttack_003,
                                                                Consts.IDs.Audio.VoClip.VO_OrcAttack_004);
                
                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_OrcAttack);


                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_OrcGetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_OrcGetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_OrcGetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_OrcGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_OrcDeath_001,
                                              Consts.IDs.Audio.VoClip.VO_OrcDeath_002,
                                              Consts.IDs.Audio.VoClip.VO_OrcDeath_003,
                                              Consts.IDs.Audio.VoClip.VO_OrcDeath_004);

            }
            else if (id == 1)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_PlantAttack,
                                                Consts.IDs.Audio.VoClip.VO_PlantAttack_001,
                                                Consts.IDs.Audio.VoClip.VO_PlantAttack_002,
                                                Consts.IDs.Audio.VoClip.VO_PlantAttack_003,
                                                Consts.IDs.Audio.VoClip.VO_PlantAttack_004);

                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_PlantAttack);


                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_PlantGetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_PlantGetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_PlantGetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_PlantGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_PlantDeath_001,
                                              Consts.IDs.Audio.VoClip.VO_PlantDeath_002,
                                              Consts.IDs.Audio.VoClip.VO_PlantDeath_003,
                                              Consts.IDs.Audio.VoClip.VO_PlantDeath_004);
            }
            else
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_HydraAttack_001,
                                                Consts.IDs.Audio.VoClip.VO_HydraAttack_002,
                                                Consts.IDs.Audio.VoClip.VO_HydraAttack_003,
                                                Consts.IDs.Audio.VoClip.VO_HydraAttack_004);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_HydraGetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_HydraGetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_HydraGetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_HydraGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_HydraDeath_001,
                                              Consts.IDs.Audio.VoClip.VO_HydraDeath_002,
                                              Consts.IDs.Audio.VoClip.VO_HydraDeath_003,
                                              Consts.IDs.Audio.VoClip.VO_HydraDeath_004);
            }
        }

        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }
    }
}
