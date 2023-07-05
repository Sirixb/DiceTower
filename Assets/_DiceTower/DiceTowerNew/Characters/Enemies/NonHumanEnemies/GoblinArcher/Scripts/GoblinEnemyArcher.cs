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
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.BA_ArcherAttack);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.GoblinGetHit_001,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_002,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_003,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.GoblinDeath_001,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_002,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_003,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_004);

            }
            else if (id == 1)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.BA_SpiderAttack);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.GoblinGetHit_001,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_002,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_003,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.GoblinDeath_001,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_002,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_003,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_004);
            }
            else
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.BA_ArcherAttack);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.GoblinGetHit_001,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_002,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_003,
                                                 Consts.IDs.Audio.VoClip.GoblinGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.GoblinDeath_001,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_002,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_003,
                                              Consts.IDs.Audio.VoClip.GoblinDeath_004);
            }
        }

        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }
    }
}
