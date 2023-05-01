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

    public abstract class EnemyBase : MonoBehaviour, IPoolObject, IEnemyBase
    {
        private EnemyBaseData _data;
        public EnemyBaseData Data => _data;

        [SerializeField] private EnemyUIControl _enemyUIControl;

        private IObjectPool<MonoBehaviour> _myPool;
        IObjectPool<MonoBehaviour> IPoolObject.MyPool => _myPool;
        public EnemyRaceType Type { get; protected set; }

        void IPoolObject.SetPool(IObjectPool<MonoBehaviour> pool)
        {
            _myPool = pool;
            transform.position = default;
            transform.rotation = Quaternion.identity;
        }

        void IPoolObject.Release()
        {
            if (_myPool != null)
            {
                _myPool.Release(this);
            }
            else
            {
                Debug.LogError($"This object {name} is not pooled");
                Destroy(this.gameObject);
            }
        }
        public virtual void OnGameStarted() { }
        public virtual void OnBetIncreased() { }

        void IEnemyBase.Init(EnemyBaseData data, Action<EnemyBase> OnPairing, Camera camera)
        {
            _data = (EnemyBaseData)data.Clone();
            _enemyUIControl.SetEventCamera(camera);
            Init(_data, OnPairing);
        }

        protected virtual void Init(EnemyBaseData data, Action<EnemyBase> OnPairing) { }
    }
}