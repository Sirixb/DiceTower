using UnityEngine;

namespace DiceTowerNew {
    /// <summary>Class that manages 2D character object behaviour</summary>
    public class WorldCharacterController : AbstractCharacterController {
        [SerializeField] private WorldStateMachineController _worldStateMachineController;

        /// <summary><see cref="WorldStateMachineController}"/> spine animation machine controller reference</summary>
        public override IStateMachine StateMachineController => _worldStateMachineController;
    }
}
