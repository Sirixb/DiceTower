using Spine;
using Spine.Unity;
using System;
using UnityEngine;
using AnimationState = Spine.AnimationState;
using Random = UnityEngine.Random;

namespace DiceTowerNew
{
    /// <summary>
    /// Abstract Manager that manages the animations of the character using Spine as tool.
    /// Its sublclasses could being the UI class <see cref="SkeletonGraphic"/> or 2D class <see cref="Spine.Unity.SkeletonAnimation"/>
    /// </summary>
    public abstract class AbstractStateMachineController<T> : MonoBehaviour, IStateMachine
        where T : ISkeletonComponent, ISkeletonAnimation, IAnimationStateComponent
    {
        [SerializeField] protected T skeletonAnimation;
        [SerializeField] protected StateMachineDatabase m_stateMachineDatabase;

        protected AnimationState m_currentState;

        /// <summary>The Skeleton get property. When this property is set, modify automatically the <see cref="m_currentState"/> field</summary>
        public T SkeletonAnimation
        {
            get => skeletonAnimation;
            set
            {
                skeletonAnimation = value;
                skeletonAnimation.OnAnimationRebuild += skeletonAnimation => m_currentState = SkeletonAnimation?.AnimationState;
            }
        }

        public AnimationState CurrentState
        {
            get
            {
                if (m_currentState is null)
                {
                    m_currentState = SkeletonAnimation?.AnimationState;

                }
                return m_currentState;
            }
        }

        /// <summary>
        /// Set a new state of animation to reproduce starting a new one since zero or replacing the last one<br></br><br></br>
        /// NOTE 1: Consider that this function is used to replace by entire the current state. If you want to call once is finished, use <see cref="AddAnimation(StateMachineAnimationType, StateMachineAnimationType[])"/><br></br>
        /// NOTE 2: To avoid problems with animation, states with different <see cref="StateMachineDatabase.StateAnimationModel.StateTrack"/> will different bones modified<br></br>
        /// NOTE 3: Set <see cref="StateMachineAnimationType.None"/> to stop the current state and the all next
        /// </summary>
        /// <param name="stateMachineAnimationType">Animation state to reproduce</param>
        /// <param name="chainedStateAdditions">[Optional] States array used to play in index chain once the first state (<paramref name="stateMachineAnimationType"/>) is complete its first loop)</param>
        public void SetAndPlayAnimation(StateMachineAnimationType stateMachineAnimationType, StateMachineAnimationType[] chainedStateAdditions = null, Action onCompleteAnimations = null, Action<StateMachineAnimationType> onStartAnimations = null)
        {
            TrackEntry entryState = null;

            // If the state has value, use it to get the animation from database
            if (stateMachineAnimationType is not StateMachineAnimationType.None)
            {
                var stateAnimationModel = m_stateMachineDatabase?.GetStateAnimationModel(SkeletonAnimation.SkeletonDataAsset, stateMachineAnimationType);
                if (stateAnimationModel is not null)
                {
                    entryState = CurrentState?.SetAnimation(
                        stateAnimationModel.StateTrack,
                        stateAnimationModel.GetRandom(),
                        stateAnimationModel.IsLoop);

                    // If the animation is Idle, set a random time to avoid that all characters start at the same time
                    if (stateMachineAnimationType is StateMachineAnimationType.Idle && entryState.Loop)
                    {
                        entryState.TrackTime = Random.Range(entryState.AnimationStart, entryState.AnimationEnd);
                    }
                }
                else
                {
                    Debug.LogWarning($"<color=red>There isn't any {stateMachineAnimationType.ToString()} skeleton animation into database that match with the skeleton {SkeletonAnimation.SkeletonDataAsset.name}</color>");
                    return;
                }

                entryState.Start += (x) => onStartAnimations?.Invoke(stateMachineAnimationType);

                // Subscribe an event tha is invoked when the first loop is finished
                entryState.Complete += OnCompleteFirstLoop;
            }

            // If not, stop every track and set to default one
            else CurrentState.SetEmptyAnimations(0);

            // Nested function that invoke Add function and unsubscribe this reference to Complete event to avoid call this more than once
            void OnCompleteFirstLoop(TrackEntry trackEntry)
            {
                if (chainedStateAdditions is not null and { Length: > 0 })
                {
                    AddAndPlayAnimation(StateMachineAnimationType.None, chainedStateAdditions, onCompleteAnimations, onStartAnimations);
                }
                else
                {
                    onCompleteAnimations?.Invoke();
                }

                entryState.Complete -= OnCompleteFirstLoop;
            }
        }

        /// <summary>
        /// Add animation to the state queue that will invoked once the current state is finish.<br></br><br></br>
        /// NOTE 1: Consider that this function is used instead of <see cref="SetAnimation(StateMachineAnimationType, StateMachineAnimationType[])"/> to reproduce once the current state is finished<br></br>
        /// NOTE 2: To avoid problems with animation, states with different <see cref="StateMachineDatabase.StateAnimationModel.StateTrack"/> will different bones modified<br></br>
        /// </summary>
        /// <param name="stateMachineAnimationType">Animation state to reproduce once the current state ends</param>
        /// <param name="chainedStateAdditions">[Optional] States array used to play in index chain</param>
        public void AddAndPlayAnimation(StateMachineAnimationType stateMachineAnimationType, StateMachineAnimationType[] chainedStateAdditions = null, Action onEndAnimations = null, Action<StateMachineAnimationType> onStartAnimations = null)
        {
            TrackEntry entryState = null;

            SpineAddAnimation(stateMachineAnimationType);

            // Check if the chained arg is not null and have value. If so, add animation to queue forach type in animation state array
            if (chainedStateAdditions is not null and { Length: > 0 })
            {
                for (int i = 0; i < chainedStateAdditions.Length; i++)
                {
                    SpineAddAnimation(chainedStateAdditions[i]);
                }
            }

            if (entryState is not null)
            {
                entryState.Complete += OnCompleteFirstLoop;
            }

            // Function use to add an animation using spine tools. It exist because it's call twice in this function
            void SpineAddAnimation(StateMachineAnimationType spineStateMachineAnimationType)
            {
                var stateAnimationModel = m_stateMachineDatabase.GetStateAnimationModel(SkeletonAnimation.SkeletonDataAsset, spineStateMachineAnimationType);

                if (stateAnimationModel is not null)
                {
                    entryState = CurrentState?.AddAnimation(
                        stateAnimationModel.StateTrack,
                        stateAnimationModel.GetRandom(),
                        stateAnimationModel.IsLoop,
                        stateAnimationModel.StateDelay);

                    // If the animation is Idle, set a random time to avoid that all characters start at the same time
                    if (stateMachineAnimationType is StateMachineAnimationType.Idle)
                    {
                        entryState.TrackTime = Random.Range(0, entryState.TrackEnd);
                    }

                    entryState.Start += (x) => onStartAnimations?.Invoke(spineStateMachineAnimationType);
                }
            }

            // Nested function that invoke Add function and unsubscribe this reference to Complete event to avoid call this more than once
            void OnCompleteFirstLoop(TrackEntry trackEntry)
            {
                onEndAnimations?.Invoke();
                entryState.Complete -= OnCompleteFirstLoop;
            }
        }
    }
}
