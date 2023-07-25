using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class WarlockBossEnemy : NonHumanEnemy
    {
        protected override void Init(EnemyBaseData data)
        {
            var uiControl = EnemyUIControl as WarlockBossEnemyUIControl;

            Debug.Log("Weackness " + EnemyData.Weakness);
            for (int i = 0; i < uiControl.DieCount; i++)
            {
                //uiControl.GetDieUI(i).SetDieColor(Utils.GetDieEffectColor(EnemyData.Weakness));
                //uiControl.GetDie3D(i).SetDieColor(Utils.GetDieEffectColor(EnemyData.Weakness));
                //uiControl.GetDieUI(i).SetDieTextColor(Color.white);
            }
            int id = PlayerPrefs.GetInt("Dungeon", 0);
            if (id == 0)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_OrcBossAttack_001,
                                                            Consts.IDs.Audio.VoClip.VO_OrcBossAttack_002,
                                                            Consts.IDs.Audio.VoClip.VO_OrcBossAttack_003,
                                                            Consts.IDs.Audio.VoClip.VO_OrcBossAttack_004);      
                
                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_OrcBossAttack);


                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_OrcBossGetHit_001,
                                                                Consts.IDs.Audio.VoClip.VO_OrcBossGetHit_002,
                                                                Consts.IDs.Audio.VoClip.VO_OrcBossGetHit_003,
                                                                Consts.IDs.Audio.VoClip.VO_OrcBossGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_OrcBossDeath_001,
                                                               Consts.IDs.Audio.VoClip.VO_OrcBossDeath_002,
                                                               Consts.IDs.Audio.VoClip.VO_OrcBossDeath_003,
                                                               Consts.IDs.Audio.VoClip.VO_OrcBossDeath_004);
            }
            else if (id == 1)
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_MothBossAttack_001,
                                                            Consts.IDs.Audio.VoClip.VO_MothBossAttack_002,
                                                            Consts.IDs.Audio.VoClip.VO_MothBossAttack_003,
                                                            Consts.IDs.Audio.VoClip.VO_MothBossAttack_004);
                
                CombatActorSounds.AttackWeaponsSounds = Utils.GetArray(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_MothBossAttack);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_MothBossGetHit_001,
                                                                Consts.IDs.Audio.VoClip.VO_MothBossGetHit_002,
                                                                Consts.IDs.Audio.VoClip.VO_MothBossGetHit_003,
                                                                Consts.IDs.Audio.VoClip.VO_MothBossGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_MothBossDeath_001,
                                                               Consts.IDs.Audio.VoClip.VO_MothBossDeath_002,
                                                               Consts.IDs.Audio.VoClip.VO_MothBossDeath_003,
                                                               Consts.IDs.Audio.VoClip.VO_MothBossDeath_004);
            }
            else
            {
                CombatActorSounds.AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_DragonBossAttack_001,
                                                            Consts.IDs.Audio.VoClip.VO_DragonBossAttack_002,
                                                            Consts.IDs.Audio.VoClip.VO_DragonBossAttack_003,
                                                            Consts.IDs.Audio.VoClip.VO_DragonBossAttack_004);

                CombatActorSounds.GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_DragonBossGetHit_001,
                                                                Consts.IDs.Audio.VoClip.VO_DragonBossGetHit_002,
                                                                Consts.IDs.Audio.VoClip.VO_DragonBossGetHit_003,
                                                                Consts.IDs.Audio.VoClip.VO_DragonBossGetHit_004);

                CombatActorSounds.DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_DragonBossDeath_001,
                                                               Consts.IDs.Audio.VoClip.VO_DragonBossDeath_002,
                                                               Consts.IDs.Audio.VoClip.VO_DragonBossDeath_003,
                                                               Consts.IDs.Audio.VoClip.VO_DragonBossDeath_004);
            }

            }

        public void ChangeDieValues(ComparisonType compType)
        {
            var data = EnemyData as WarlockBossEnemyData;
            var uiControl = EnemyUIControl as WarlockBossEnemyUIControl;

            // Change enemy color here.
            uiControl.ChangeEnemyColor(compType);

            //var color = compType == ComparisonType.Even ? Color.red : new Color(0.4f, 0.4f, 0.4f, 1.0f);
            

            data.CurrentGroupIndex = compType == ComparisonType.Even ? 0 : 1;
        }

        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }

        /// <summary>
        /// Change Warlock text material if player attack missed.
        /// </summary>
        /// <param name="wasPlayerAttackMissed"></param>
        public void ChangeTextMaterial(bool wasPlayerAttackMissed)
        {
            (EnemyUIControl as WarlockBossEnemyUIControl)?.ChangeTextMaterial(wasPlayerAttackMissed);
        }
    }
}
