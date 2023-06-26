using System;

namespace DiceTowerNew {
    /// <summary>Interface that define spine animator state</summary>
    public interface IStateMachine {
        /// <summary>
        /// Set a new state of animation to reproduce starting a new one since zero or replacing the last one<br></br><br></br>
        /// NOTE 1: Consider that this function is used to replace by entire the current state. If you want to call once is finished, use <see cref="AddAnimation(StateMachineAnimationType, StateMachineAnimationType[])"/><br></br>
        /// NOTE 2: To avoid problems with animation, states with different <see cref="StateMachineDatabase.StateAnimationModel.StateTrack"/> will different bones modified<br></br>
        /// NOTE 3: Set <see cref="StateMachineAnimationType.None"/> to stop the current state and the all next
        /// </summary>
        /// <param name="stateMachineAnimationType">Animation state to reproduce</param>
        /// <param name="chainedStateAdditions">[Optional] States array used to play in index chain once the first state (<paramref name="stateMachineAnimationType"/>) is complete its first loop)</param>
        void SetAndPlayAnimation(StateMachineAnimationType stateMachineAnimationType, StateMachineAnimationType[] chainedStateAdditions = null, Action onCompleteAnimations = null, Action<StateMachineAnimationType> onStartAnimations = null);

        /// <summary>
        /// Add animation to the state queue that will invoked once the current state is finish.<br></br><br></br>
        /// NOTE 1: Consider that this function is used instead of <see cref="SetAnimation(StateMachineAnimationType, StateMachineAnimationType[])"/> to reproduce once the current state is finished<br></br>
        /// NOTE 2: To avoid problems with animation, states with different <see cref="StateMachineDatabase.StateAnimationModel.StateTrack"/> will different bones modified<br></br>
        /// </summary>
        /// <param name="stateMachineAnimationType">Animation state to reproduce once the current state ends</param>
        /// <param name="chainedStateAdditions">[Optional] States array used to play in index chain</param>
        void AddAndPlayAnimation(StateMachineAnimationType stateMachineAnimationType, StateMachineAnimationType[] chainedStateAdditions = null, Action onEndAnimations = null, Action<StateMachineAnimationType> onStartAnimations = null);
    }
}
