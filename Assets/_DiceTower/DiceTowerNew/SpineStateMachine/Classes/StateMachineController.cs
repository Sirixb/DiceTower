using Spine;
using Spine.Unity;
using UnityEngine;
using AnimationState = Spine.AnimationState;

namespace DiceTowerNew {
    /// <summary>Manager that manages the animations of the character using Spine as tool</summary>
    public class StateMachineController : MonoBehaviour
    {
        [SerializeField] private SkeletonAnimation skeletonAnimation;
        [SerializeField] private StateMachineDatabase m_stateMachineDatabase;

        private AnimationState m_currentState;

        /// <summary>The Skeleton get property. When this property is set, modify automatically the <see cref="m_currentState"/> field</summary>
        public SkeletonAnimation SkeletonAnimation { 
            get => skeletonAnimation; 
            set { 
                skeletonAnimation = value;
                m_currentState = skeletonAnimation?.AnimationState;
            }
        }

        private void Start() { 
            m_currentState = SkeletonAnimation?.AnimationState;
            skeletonAnimation.OnAnimationRebuild += skeletonAnimation => m_currentState = SkeletonAnimation?.AnimationState;
        }

        /// <summary>
        /// Set a new state of animation to reproduce starting a new one since zero or replacing the last one<br></br><br></br>
        /// NOTE 1: Consider that this function is used to replace by entire the current state. If you want to call once is finished, use <see cref="AddAnimation(StateMachineAnimationType, StateMachineAnimationType[])"/><br></br>
        /// NOTE 2: To avoid problems with animation, states with different <see cref="StateMachineDatabase.StateAnimationModel.StateTrack"/> will different bones modified<br></br>
        /// NOTE 3: Set <see cref="StateMachineAnimationType.None"/> to stop the current state and the all next
        /// </summary>
        /// <param name="stateMachineAnimationType">Animation state to reproduce</param>
        /// <param name="chainedStateAdditions">[Optional] States array used to play in index chain once the first state (<paramref name="stateMachineAnimationType"/>) is complete its first loop)</param>
        public void SetAnimation(StateMachineAnimationType stateMachineAnimationType, StateMachineAnimationType[] chainedStateAdditions = null) {
            // If the state has value, use it to get the animation from database
            if (stateMachineAnimationType is not StateMachineAnimationType.None) { 
                var stateAnimationModel = m_stateMachineDatabase?.GetStateAnimationModel(SkeletonAnimation.skeletonDataAsset, stateMachineAnimationType);
                TrackEntry entryState = null;
                if (stateAnimationModel is not null) {
                        entryState = m_currentState?.SetAnimation(
                            stateAnimationModel.StateTrack,
                            stateAnimationModel.GetRandom(),
                            stateAnimationModel.IsLoop);

                

                    // Check if the chained arg is not null and have value. If so,Subscribe to Complete event a function that call the Add function and then unsubscribe the event
                    if (entryState is not null && chainedStateAdditions is not null and { Length: > 0 })
                        entryState.Complete += OnCompleteFirstLoop;
                }
                // Nested function that invoke Add function and unsubscribe this reference to Complete event to avoid call this more than once
                void OnCompleteFirstLoop(TrackEntry trackEntry) {
                    AddAnimation(StateMachineAnimationType.None, chainedStateAdditions);
                    entryState.Complete -= OnCompleteFirstLoop;
                }
            }

            // If not, stop every track and set to default one
             else m_currentState.SetEmptyAnimations(0);
        }

        /// <summary>
        /// Add animation to the state queue that will invoked once the current state is finish.<br></br><br></br>
        /// NOTE 1: Consider that this function is used instead of <see cref="SetAnimation(StateMachineAnimationType, StateMachineAnimationType[])"/> to reproduce once the current state is finished<br></br>
        /// NOTE 2: To avoid problems with animation, states with different <see cref="StateMachineDatabase.StateAnimationModel.StateTrack"/> will different bones modified<br></br>
        /// </summary>
        /// <param name="stateMachineAnimationType">Animation state to reproduce once the current state ends</param>
        /// <param name="chainedStateAdditions">[Optional] States array used to play in index chain</param>
        public void AddAnimation(StateMachineAnimationType stateMachineAnimationType, StateMachineAnimationType[] chainedStateAdditions = null) {
            var stateAnimationModel = m_stateMachineDatabase.GetStateAnimationModel(SkeletonAnimation.skeletonDataAsset, stateMachineAnimationType);
            if (stateAnimationModel is not null) 
                m_currentState?.AddAnimation(
                    stateAnimationModel.StateTrack, 
                    stateAnimationModel.GetRandom(),
                    stateAnimationModel.IsLoop,
                    stateAnimationModel.StateDelay);

            // Check if the chained arg is not null and have value. If so, add animation to queue forach type in animation state array
            if (chainedStateAdditions is not null and { Length: > 0 }) 
                for (int i = 0; i < chainedStateAdditions.Length; i++) {
                    var animationStateType = chainedStateAdditions[i];
                    AddAnimation(animationStateType);
                }
        }


        //Dummy
        public StateMachineAnimationType stateMachineAnimationType;
        public StateMachineAnimationType[] secuence;
        public void SetAnimation() {
            SetAnimation(stateMachineAnimationType, secuence);
        }
        
        public void AddAnimation() {
            AddAnimation(stateMachineAnimationType, secuence);
        }
        //Dummy
    }
}
