using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DiceTower
{
    /// <summary>
    /// PoolManager class is a service used to handle objects pooling.
    /// </summary>
    /// <param name="Instance">Instance of the PoolManager </param>
    /// <param name="_poolDictionary">A dictionary of the IObjectPool of MonoBehaviour</param>
    /// <param name="_assetsManager">AssetsManager instance</param>
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance = null;

        private Dictionary<string, IObjectPool<MonoBehaviour>> _poolDictionary;

        private AssetsManager _assetsManager;

        void Awake()
        {
            //if (Instance == null)
            //{
            //    Instance = this;
            //}

            //if (Instance != this)
            //{
            //    Destroy(gameObject);
            //}

            //_assetsManager = ServiceLocator.Instance.GetService<AssetsManager>();
            _poolDictionary = new Dictionary<string, IObjectPool<MonoBehaviour>>();
        }

        public void InitDependencies(AssetsManager assetManager)
        {
            _assetsManager = assetManager;
        }

        /// <summary>
        /// Creates a pool of objects of type T.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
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
        /// <summary>
        /// Spawns an object from the pool.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        /// <returns>A MonoBehaviour object</returns>
        public T Spawn<T>(string id) where T : MonoBehaviour
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                CreatePool<T>(id);
            }

            return (T)_poolDictionary[id].Get();
        }
        /// <summary>
        /// Spawns an object from the pool with a given position and parent transform.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <param name="position">The position at which the object will be spawned</param>
        /// <param name="parent">The Transform of the parent of the spawned object</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        /// <returns>A MonoBehaviour object</returns>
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
        /// <summary>
        /// Initializes an object pool.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        /// <returns>A MonoBehaviour object</returns>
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
        /// <summary>
        /// Takes an object from the pool.
        /// </summary>
        /// <param name="objectBase">The MonoBehaviour object to take from the pool</param>
        private void TakeFromPool(MonoBehaviour objectBase)
        {
            objectBase.gameObject.SetActive(true);
        }
        /// <summary>
        /// Removes an object from the pool.
        /// </summary>
        /// <param name="objectBase">The MonoBehaviour object to remove from the pool</param>
        private void RemoveFromPool(MonoBehaviour objectBase)
        {
            objectBase.gameObject.SetActive(false);
        }
        /// <summary>
        /// Checks if the service is ready.
        /// </summary>
        /// <returns>True if the service is ready</returns>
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

}