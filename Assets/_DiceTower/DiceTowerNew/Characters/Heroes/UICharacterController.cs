using Doozy.Runtime.Reactor.Animators;
using Spine.Unity.Examples;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace DiceTowerNew {
    /// <summary>Class that manages UI character object behaviour</summary>
    public class UICharacterController : AbstractCharacterController, ICombatActor
    {
        [SerializeField] private UIStateMachineController _UIStateMachineController;
        [SerializeField] private OutlineSkeletonGraphic _outlineSkeletonGraphic;
        [SerializeField] private UIAnimator _uiAnimator;
        [SerializeField] private TMP_Text _damageText;

        private Coroutine _waitForFeedbackEnds;

        /// <summary><see cref="UIStateMachineController}"/> spine animation machine controller reference</summary>
        public override IStateMachine StateMachineController => _UIStateMachineController;

        // this should not be here
        private CombatActorSounds _combatActorSounds = new CombatActorSounds() 
        {
           AttackSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_WarriorAttack_001, 
                                         Consts.IDs.Audio.VoClip.VO_WarriorAttack_002, 
                                         Consts.IDs.Audio.VoClip.VO_WarriorAttack_003, 
                                         Consts.IDs.Audio.VoClip.VO_WarriorAttack_004), 

           GetHitSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_WarriorGetHit_001,
                                         Consts.IDs.Audio.VoClip.VO_WarriorGetHit_002,
                                         Consts.IDs.Audio.VoClip.VO_WarriorGetHit_003,
                                         Consts.IDs.Audio.VoClip.VO_WarriorGetHit_004),

           DeathSounds = Utils.GetArray(Consts.IDs.Audio.VoClip.VO_WarriorDeath_001,
                                        Consts.IDs.Audio.VoClip.VO_WarriorDeath_002,
                                        Consts.IDs.Audio.VoClip.VO_WarriorDeath_003,
                                        Consts.IDs.Audio.VoClip.VO_WarriorDeath_004),
        };

        public CombatActorSounds CombatActorSounds => _combatActorSounds;
      

        /// <summary>Define if the character will active or deactive the outline rendering</summary>
        /// <param name="showOutline">Is is true active the outline</param>
        public void SetOutline(bool showOutline) 
        {
            (showOutline ? (Action)_outlineSkeletonGraphic.EnableOutlineRendering : _outlineSkeletonGraphic.DisableOutlineRendering).Invoke();
        }

        /// <summary>Define the damage that the player received. The animation will be Ping-Pong to reset its values</summary>
        /// <param name="damageText">Text of the damage</param>
        public void ShowDamageFeedback(string damageText) 
        {
            _damageText.gameObject.SetActive(true);

            if (!string.IsNullOrEmpty(damageText)) 
            {
                _damageText.text = damageText;
                _uiAnimator.Play();

                if (_waitForFeedbackEnds is null)
                    _waitForFeedbackEnds = StartCoroutine(WaitForEndAnimation());
            }

            IEnumerator WaitForEndAnimation() 
            {
                yield return new WaitForSeconds(2);
                _uiAnimator.Stop();
                _damageText.gameObject.SetActive(false);
                _waitForFeedbackEnds = null;
            }
        }
    }
}
