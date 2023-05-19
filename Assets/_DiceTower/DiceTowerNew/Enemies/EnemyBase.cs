using Spine.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Pool;

namespace DiceTowerNew
{
    //public abstract class EnemyBase<T> : EnemyBase where T : EnemyBaseData
    //{

    //    protected abstract void OnInit(T data, Action<EnemyBase> OnPairing);
    //}

    public interface IEnemyBase
    {
        public void Init(EnemyBaseData data, Action<EnemyBase> OnPairing, Camera camera);

    }

    public abstract class EnemyBase : PoolManagedBehavior, IEnemyBase
    {
        private EnemyBaseData _data;
        public EnemyBaseData Data => _data;


        [field: SerializeField] public EnemyUIControl EnemyUIControl { get; protected set; }

        public EnemyRaceType Type { get; protected set; }
        [field: SerializeField] public WorldStateMachineController StateMachineController { get; private set; }

        public virtual void OnGameStarted() { }
        public abstract void OnBetIncreased();

        void IEnemyBase.Init(EnemyBaseData data, Action<EnemyBase> OnPairing, Camera camera)
        {
            _data = (EnemyBaseData)data.Clone();
            EnemyUIControl.SetEventCamera(camera);
            Init(_data, OnPairing);
        }

        public abstract void InteractionEnabled(bool enabled);

        protected virtual void Init(EnemyBaseData data, Action<EnemyBase> OnPairing) { }
    }
}