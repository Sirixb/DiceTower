using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>Enemy variant that will be used only in enemies of type monster</summary>
    public class HumanEnemy : EnemyBase<HumanEnemyData, HumanEnemyUIControl>
    {
        [field: SerializeField] public HeroType Type { get; protected set; }
        [field: SerializeField] public override HumanEnemyUIControl EnemyUIControl { get; set; }

        protected override void Init(EnemyBaseData data)
        {
            CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.WarriorAttack_001,
                                                            Consts.IDs.Audio.VoClip.WarriorAttack_002,
                                                            Consts.IDs.Audio.VoClip.WarriorAttack_003,
                                                            Consts.IDs.Audio.VoClip.WarriorAttack_004);

            CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.WarriorGetHit_001,
                                                            Consts.IDs.Audio.VoClip.WarriorGetHit_002,
                                                            Consts.IDs.Audio.VoClip.WarriorGetHit_003,
                                                            Consts.IDs.Audio.VoClip.WarriorGetHit_004);

            CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.WarriorDeath_001,
                                                           Consts.IDs.Audio.VoClip.WarriorDeath_002,
                                                           Consts.IDs.Audio.VoClip.WarriorDeath_003,
                                                           Consts.IDs.Audio.VoClip.WarriorDeath_004);
        }

        public override void OnBetIncreased()
        {
        }
    }
}