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

        private Dictionary<string, IObjectPool<GameObject>> _poolDictionary;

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
            _poolDictionary = new Dictionary<string, IObjectPool<GameObject>>();
        }


        private void CreatePool(string id)
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                _poolDictionary.Add(id, new ObjectPool<GameObject>(
                    () => IntializePool(id),
                    TakeFromPool,
                    RemoveFromPool)
                );
            }
        }

        public GameObject Spawn(string id)
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                CreatePool(id);
            }

            return _poolDictionary[id].Get();
        }

        public GameObject Spawn(string id, Vector3 position, Transform parent)
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                CreatePool(id);
            }

            _poolDictionary[id].Get(out GameObject spawnedObject);
            spawnedObject.transform.position = position;
            spawnedObject.transform.parent = parent;
            return spawnedObject;
        }

        private GameObject IntializePool(string id)
        {
            GameObject prefab = _assetsManager.LoadPrefab(id);
            GameObject objectBase = Instantiate(prefab);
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

        private void TakeFromPool(GameObject objectBase)
        {
            objectBase.gameObject.SetActive(true);
        }

        private void RemoveFromPool(GameObject objectBase)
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
        protected IObjectPool<GameObject> MyPool { get; }
        public void SetPool(IObjectPool<GameObject> pool);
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