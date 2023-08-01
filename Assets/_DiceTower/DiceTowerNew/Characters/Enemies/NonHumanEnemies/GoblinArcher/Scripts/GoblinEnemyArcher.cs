using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class GoblinEnemyArcher : NonHumanEnemy
    {
        protected override void Init(EnemyBaseData data)
        {
            int id = PlayerPrefs.GetInt("Dungeon", 0);
            if (id == 0)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_GoblinAttack_001,
                                                Consts.IDs.Audio.VoClip.VO_GoblinAttack_002,
                                                Consts.IDs.Audio.VoClip.VO_GoblinAttack_003,
                                                Consts.IDs.Audio.VoClip.VO_GoblinAttack_004); 
                
                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_ArcherAttack);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_GoblinGetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_GoblinGetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_GoblinGetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_GoblinGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_GoblinDeath_001,
                                              Consts.IDs.Audio.VoClip.VO_GoblinDeath_002,
                                              Consts.IDs.Audio.VoClip.VO_GoblinDeath_003,
                                              Consts.IDs.Audio.VoClip.VO_GoblinDeath_004);

            }
            else if (id == 1)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_SpiderAttack);

                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_SpiderAttackVFX);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_SpiderGetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_SpiderGetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_SpiderGetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_SpiderGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_SpiderDeath_001,
                                              Consts.IDs.Audio.VoClip.VO_SpiderDeath_002,
                                              Consts.IDs.Audio.VoClip.VO_SpiderDeath_003,
                                              Consts.IDs.Audio.VoClip.VO_SpiderDeath_004);
            }
            else
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_GolemAttack_001,
                                                Consts.IDs.Audio.VoClip.VO_GolemAttack_002,
                                                Consts.IDs.Audio.VoClip.VO_GolemAttack_003,
                                                Consts.IDs.Audio.VoClip.VO_GolemAttack_004);
                
                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_StoneElementalAttack);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_GolemGetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_GolemGetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_GolemGetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_GolemGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_GolemDeath_001,
                                              Consts.IDs.Audio.VoClip.VO_GolemDeath_002,
                                              Consts.IDs.Audio.VoClip.VO_GolemDeath_003,
                                              Consts.IDs.Audio.VoClip.VO_GolemDeath_004);
            }
        }

        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }
    }
}
