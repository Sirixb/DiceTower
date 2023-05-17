using UnityEngine;

namespace DiceTowerNew {
    /// <summary>Abstract class that manages the character object behaviour</summary>
    public abstract class AbstractCharacterController : PoolManagedBehavior {
        /// <summary>Annonymous spine animation machine controller reference</summary>
        [SerializeField] public abstract IStateMachine StateMachineController { get; }
    }
}
