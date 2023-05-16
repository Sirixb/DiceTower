using UnityEngine;

namespace DiceTowerNew {
    public class CharacterController : PoolManagedBehavior {
        [field: SerializeField] public StateMachineController StateMachineController { get; private set; }
    }
}
