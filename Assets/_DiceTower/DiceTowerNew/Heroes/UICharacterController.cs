using Spine.Unity.Examples;
using System;
using UnityEngine;

namespace DiceTowerNew {
    /// <summary>Class that manages UI character object behaviour</summary>
    public class UICharacterController : AbstractCharacterController {
        [SerializeField] private UIStateMachineController _UIStateMachineController;
        [SerializeField] private OutlineSkeletonGraphic _outlineSkeletonGraphic;

        /// <summary><see cref="UIStateMachineController}"/> spine animation machine controller reference</summary>
        public override IStateMachine StateMachineController => _UIStateMachineController;

        /// <summary>Define if the character will active or deactive the outline rendering</summary>
        /// <param name="showOutline">Is is true active the outline</param>
        public void SetOutline(bool showOutline) 
        {
            (showOutline ? (Action)_outlineSkeletonGraphic.EnableOutlineRendering : _outlineSkeletonGraphic.DisableOutlineRendering).Invoke();
        }
    }
}
