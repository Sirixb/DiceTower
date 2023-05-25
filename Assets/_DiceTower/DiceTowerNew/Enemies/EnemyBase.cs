using System;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class EnemyBase : PoolManagedBehavior, IEnemyBase
    {
        [field: SerializeField] public EnemyUIControl EnemyUIControl { get; protected set; }
        [field: SerializeField] public WorldStateMachineController StateMachineController { get; private set; }

        public EnemyBaseData Data { get; set; }
        
        public virtual void OnGameStarted() { }
        public abstract void OnBetIncreased();

        void IEnemyBase.Init(EnemyBaseData data, Action<EnemyBase> OnPairing, Camera camera)
        {
            Data = (EnemyBaseData)data.Clone();
            EnemyUIControl.SetEventCamera(camera);
            EnemyUIControl.Configure(this);
            Init(Data, OnPairing);
        }
        protected abstract void Init(EnemyBaseData data, Action<EnemyBase> OnPairing);

        public abstract void InteractionEnabled(bool enabled);

        /// <summary>Define if the enemy will active the custom material component that active the outline</summary>
        /// <param name="isSetOutline">Is is true active the outline</param>
        public void SetOutline(bool isSetOutline) 
        {
            EnemyUIControl.SetOutline(isSetOutline);
        }

        /// <summary>Define the damage that the enemy received. The animation will be Ping-Pong to reset its values</summary>
        /// <param name="damageText">Text of the damage</param>
        public void ShowDamageFeedback(string damageText) 
        {
            EnemyUIControl.ShowDamageFeedback(damageText);
        }
        
        /// <summary>Register the enemy scale once was instantiated and set its parent and position</summary>
        public void SetStartingScale() 
        {
            EnemyUIControl.SetStartingScale();
        }

        /// <summary>Modify the enemy transform scale using DoTween. Its default scale is multiplied by increase percentage</summary>
        /// <param name="isIncreasing">If is increasing or setting as default</param>
        public void ModifyScale(bool isIncreasing) 
        {
            EnemyUIControl.ModifyScale(isIncreasing);
        }

    }
}