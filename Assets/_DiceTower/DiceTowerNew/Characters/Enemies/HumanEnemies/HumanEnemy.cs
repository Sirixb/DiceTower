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
            CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_WarriorAttack_001,
                                                            Consts.IDs.Audio.VoClip.VO_WarriorAttack_002,
                                                            Consts.IDs.Audio.VoClip.VO_WarriorAttack_003,
                                                            Consts.IDs.Audio.VoClip.VO_WarriorAttack_004);
            
            CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_WarriorAttack);

            CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_WarriorGetHit_001,
                                                            Consts.IDs.Audio.VoClip.VO_WarriorGetHit_002,
                                                            //Consts.IDs.Audio.VoClip.VO_WarriorGetHit_003,
                                                            Consts.IDs.Audio.VoClip.VO_WarriorGetHit_004);

            CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_WarriorDeath_001,
                                                           Consts.IDs.Audio.VoClip.VO_WarriorDeath_002,
                                                           Consts.IDs.Audio.VoClip.VO_WarriorDeath_003,
                                                           Consts.IDs.Audio.VoClip.VO_WarriorDeath_004);
        }

        public override void OnBetIncreased()
        {
        }
    }
}