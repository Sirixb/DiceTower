using UnityEngine;

namespace DiceTowerNew {
    /// <summary>Class that manages UI character object behaviour</summary>
    public class UICharacterController : AbstractCharacterController {
        [SerializeField] private UIStateMachineController _UIStateMachineController;

        /// <summary><see cref="UIStateMachineController}"/> spine animation machine controller reference</summary>
        public override IStateMachine StateMachineController => _UIStateMachineController;
    }
}
