using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Pool;

namespace DiceTowerNew
{
    public class PoolManagedBehavior : MonoBehaviour, IPoolObject
    {
        private IObjectPool<MonoBehaviour> _myPool;
        IObjectPool<MonoBehaviour> IPoolObject.MyPool => _myPool;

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
    }
}
