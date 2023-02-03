using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

namespace _DiceTower.Scripts.Utilities
{
    public class PoolManager : MonoBehaviour, IService
    {
        public static PoolManager Instance = null;

        private Dictionary<string, IObjectPool<MonoBehaviour>> _poolDictionary;

        private AssetsManager _assetsManager;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            if (Instance != this)
            {
                Destroy(gameObject);
            }

            _assetsManager = ServiceLocator.Instance.GetService<AssetsManager>();
            _poolDictionary = new Dictionary<string, IObjectPool<MonoBehaviour>>();
        }


        private void CreatePool<T>(string id) where T : MonoBehaviour
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                _poolDictionary.Add(id, new ObjectPool<MonoBehaviour>(
                    () => IntializePool<T>(id),
                    TakeFromPool,
                    RemoveFromPool)
                );
            }
        }

        public T Spawn<T>(string id) where T : MonoBehaviour
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                CreatePool<T>(id);
            }

            return (T)_poolDictionary[id].Get();
        }

        public T Spawn<T>(string id, Vector3 position, Transform parent) where T : MonoBehaviour
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                CreatePool<T>(id);
            }

            _poolDictionary[id].Get(out MonoBehaviour spawnedObject);
            spawnedObject.transform.position = position;
            spawnedObject.transform.parent = parent;
            return (T)spawnedObject;
        }

        private MonoBehaviour IntializePool<T>(string id) where T : MonoBehaviour
        {
            MonoBehaviour prefab = _assetsManager.LoadPrefab<T>(id);
            MonoBehaviour objectBase = Instantiate(prefab);
            if (objectBase.GetComponent<IPoolObject>() != null)
            {
                objectBase.GetComponent<IPoolObject>().SetPool(_poolDictionary[id]);
            }
            else
            {
                Debug.LogError($"This {id} is not an IPoolObject");
            }

            return objectBase;
        }

        private void TakeFromPool(MonoBehaviour objectBase)
        {
            objectBase.gameObject.SetActive(true);
        }

        private void RemoveFromPool(MonoBehaviour objectBase)
        {
            objectBase.gameObject.SetActive(false);
        }

        public bool IsReady()
        {
            return true;
        }
    }

    public interface IPoolObject
    {
        protected IObjectPool<MonoBehaviour> MyPool { get; }
        public void SetPool(IObjectPool<MonoBehaviour> pool);
        public void Release();
    }

// public class OtherPoolObject : MonoBehaviour
// {
//     public IObjectPool<OtherPoolObject> myPool;
//     public void SetPool(IObjectPool<OtherPoolObject> pool)
//     {
//         myPool = pool;
//     }
//
//     public void Release()
//     {
//         if (myPool != null)
//         {
//         myPool.Release(this);
//
//         }
//         else
//         {
//             Debug.LogError($"This object {name} is not pooled");
//             Destroy(this.gameObject);
//         }
//     }
// }
}