using Doozy.Runtime.Mody.Actions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

namespace DiceTowerNew
{
    public enum PoolType
    {
        EnemyPool,
        PlayerDicePool,
        RoomUIPool,
        HeroPool,

    }

    /// <summary>
    /// PoolManager class is a service used to handle objects pooling.
    /// </summary>
    /// <param name="Instance">Instance of the PoolManager </param>
    /// <param name="_poolDictionary">A dictionary of the IObjectPool of MonoBehaviour</param>
    /// <param name="_assetsManager">AssetsManager instance</param>
    public class PoolManager
    {
        private Dictionary<PoolType, Dictionary<Type, IObjectPool<MonoBehaviour>>> _poolDictionary;

        private readonly GameAssetsManager _assetsManager;

        public PoolManager(GameAssetsManager assetDatabase)
        {
            _assetsManager = assetDatabase;
            _poolDictionary = new Dictionary<PoolType, Dictionary<Type, IObjectPool<MonoBehaviour>>>();
        }


        /// <summary>
        /// Spawns an object from the pool.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        /// <returns>A MonoBehaviour object</returns>
        public T Spawn<T>(PoolType id, string objectID) where T : MonoBehaviour
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                CreatePool<T>(id, objectID, null);
            }

            return (T)_poolDictionary[id][typeof(T)].Get();
        }

        /// <summary>
        /// Creates a pool of objects of type T.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        private void CreatePool<T>(PoolType id, string objectID, Transform parent) where T : MonoBehaviour
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                _poolDictionary.Add(id, new Dictionary<Type, IObjectPool<MonoBehaviour>> { { typeof(T), CreatePooledObject<T>(id, objectID, parent) } });
            }
            else
            {
                if (!_poolDictionary[id].ContainsKey(typeof(T)))
                {
                    _poolDictionary[id].Add(typeof(T), CreatePooledObject<T>(id, objectID, parent));
                }
                else
                {
                    _poolDictionary[id][typeof(T)] = CreatePooledObject<T>(id, objectID, parent);
                }
            }
        }

        private ObjectPool<MonoBehaviour> CreatePooledObject<T>(PoolType id, string objectID, Transform parent) where T : MonoBehaviour
        {
            return new ObjectPool<MonoBehaviour>(
                     () => IntializePool<T>(id, objectID, parent),
                     TakeFromPool,
                     RemoveFromPool,
                     OnDestroyObject);
        }

        /// <summary>
        /// Spawns an object from the pool with a given position and parent transform.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <param name="position">The position at which the object will be spawned</param>
        /// <param name="parent">The Transform of the parent of the spawned object</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        /// <returns>A MonoBehaviour object</returns>
        public T Spawn<T>(PoolType id, string objectID, Vector3 position, Transform parent) where T : MonoBehaviour
        {
            if (!_poolDictionary.ContainsKey(id) || !_poolDictionary[id].ContainsKey(typeof(T)))
            {
                CreatePool<T>(id, objectID, parent);
            }

            //_poolDictionary[id].Get(out MonoBehaviour spawnedObject);
            var spawnedObject = GetPooledPobject<T>(id).Get();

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
        private MonoBehaviour IntializePool<T>(PoolType id, string objectID, Transform parent) where T : MonoBehaviour
        {
            MonoBehaviour prefab = _assetsManager.LoadPrefab<T>(objectID);
            MonoBehaviour objectBase = UnityEngine.Object.Instantiate(prefab, parent);

            if (objectBase.GetComponent<IPoolObject>() != null)
            {
                objectBase.GetComponent<IPoolObject>().SetPool(GetPooledPobject<T>(id));
            }
            else
            {
                Debug.LogError($"This {id} is not an IPoolObject");
            }

            return objectBase;
        }

        private IObjectPool<MonoBehaviour> GetPooledPobject<T>(PoolType id) where T : MonoBehaviour
        {
            return _poolDictionary[id][typeof(T)];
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

        private void OnDestroyObject(MonoBehaviour obj)
        {
            UnityEngine.Object.Destroy(obj.gameObject);
        }

        public void DestroyPools()
        {
            foreach (var pools in _poolDictionary.Values)
            {
                //Info: This method calls "OnDestroyObject" for all the objects in all pools
                pools.Clear();
            }
        }
    }

    public interface IPoolObject
    {
        protected IObjectPool<MonoBehaviour> MyPool { get; }
        public void SetPool(IObjectPool<MonoBehaviour> pool);
        public void Release();
    }

}