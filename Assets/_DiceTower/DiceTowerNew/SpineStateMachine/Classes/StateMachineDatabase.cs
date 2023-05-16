using Spine.Unity;
using System;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew 
{
    /// <summary>Database that contains every possible animation model used in <see cref="StateMachineController"/> to set a new state for any character</summary>
    [CreateAssetMenu(fileName = nameof(StateMachineDatabase), menuName = "DiceTowerScriptables/" + nameof(StateMachineDatabase))]
    public class StateMachineDatabase : ScriptableObject 
    {
        [SerializeField] private StateSkeletonModel[] stateMachineSkeletorModels;

        /// <summary>Get a <see cref="StateAnimationModel"/> according the <paramref name="skeletonDataAsset"/> used to animate a chracter</summary>
        /// <param name="skeletonDataAsset">An asset that contains animations</param>
        /// <param name="stateMachineAnimationType">The animation of the character that will play</param>
        /// <returns>The searched animation model with all necessary animation data</returns>
        public StateAnimationModel GetStateAnimationModel(SkeletonDataAsset skeletonDataAsset, StateMachineAnimationType stateMachineAnimationType) 
            => stateMachineSkeletorModels
                ?.FirstOrDefault(x => x.SkeletonDataAsset == skeletonDataAsset)
                ?.StateMachineAnimationModels
                ?.FirstOrDefault(x => x.StateMachineType == stateMachineAnimationType);

        /// <summary>Model that contain the possible <see cref="StateAnimationModel"/>s of the set <see cref="SkeletonDataAsset"/></summary>
        [Serializable] public class StateSkeletonModel 
        { 
            /// <summary>The main asset that contains the necessary data to play an animation. It's used as an ID to associate its data with its models</summary>
            [field: SerializeField] public SkeletonDataAsset SkeletonDataAsset { get; private set; }
            [field: SerializeField] public StateAnimationModel[] StateMachineAnimationModels { get; private set; }
        }

        /// <summary>Model that contains information used to Set or Add a new animation</summary>
        [Serializable] public class StateAnimationModel 
        {
            [field: SerializeField] public StateMachineAnimationType StateMachineType { get; private set; }
            [field: SerializeField] public int StateTrack { get; private set; }
            [field: SerializeField] public bool IsLoop { get; private set; }
            [field: SerializeField] public float StateDelay { get; private set; }
            [field: SerializeField] public AnimationReferenceAsset[] AnimationReferenceAssets { get; private set; }

            /// <summary>Get the first <see cref="AnimationReferenceAsset"/> configured into array in database</summary>
            public AnimationReferenceAsset GetFirst() => AnimationReferenceAssets?.FirstOrDefault();

            /// <summary>Get randomly an <see cref="AnimationReferenceAsset"/> configured into array in database</summary>
            public AnimationReferenceAsset GetRandom() => AnimationReferenceAssets?[UnityEngine.Random.Range(0, AnimationReferenceAssets.Length)];
        }
    }
}
