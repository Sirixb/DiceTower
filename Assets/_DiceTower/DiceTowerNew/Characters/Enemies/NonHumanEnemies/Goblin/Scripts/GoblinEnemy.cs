using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class GoblinEnemy : NonHumanEnemy
    {
        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }

        protected override void Init(EnemyBaseData data)
        {
            int id = PlayerPrefs.GetInt("Dungeon", 0);
            if (id == 0)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_GoblinAttack_001,
                                                 Consts.IDs.Audio.VoClip.VO_GoblinAttack_002,
                                                 Consts.IDs.Audio.VoClip.VO_GoblinAttack_003,
                                                 Consts.IDs.Audio.VoClip.VO_GoblinAttack_004);

                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_GoblinAttack);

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
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_SlimeAttack);

                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_SlimeAttackVFX);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_SlimeGetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_SlimeGetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_SlimeGetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_SlimeGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_SlimeDeath_001,
                                               Consts.IDs.Audio.VoClip.VO_SlimeDeath_002,
                                               Consts.IDs.Audio.VoClip.VO_SlimeDeath_003,
                                               Consts.IDs.Audio.VoClip.VO_SlimeDeath_004);
            }
            else
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_FireElemental1Attack);
                                                

                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_FireElementalesAttackVFX);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_FireElemental1GetHit_001,
                                                 Consts.IDs.Audio.VoClip.VO_FireElemental1GetHit_002,
                                                 Consts.IDs.Audio.VoClip.VO_FireElemental1GetHit_003,
                                                 Consts.IDs.Audio.VoClip.VO_FireElemental1GetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_FireElemental1Death_001,
                                               Consts.IDs.Audio.VoClip.VO_FireElemental1Death_002,
                                               Consts.IDs.Audio.VoClip.VO_FireElemental1Death_003,
                                               Consts.IDs.Audio.VoClip.VO_FireElemental1Death_004);
            }
        }
    }
}