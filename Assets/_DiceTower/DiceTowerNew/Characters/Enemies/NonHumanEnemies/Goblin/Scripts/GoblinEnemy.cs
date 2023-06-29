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
            CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.BA_GoblinAttack);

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
}