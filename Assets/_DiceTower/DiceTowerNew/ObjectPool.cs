using System;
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
        EnemyDicePool,
        RoomUIPool,
        HeroFrontPool,
        HeroBackPool,
        NPCPool,
        MinigamePool,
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
        public T Spawn<T>(PoolType id, string objectID, Vector3? position = null, Transform parent = null) where T : MonoBehaviour
        {
            // Check if the pool exists
            if (!_poolDictionary.ContainsKey(id) || !_poolDictionary[id].ContainsKey(typeof(T)))
            {
                CreatePool<T>(id, objectID, parent);
            }

            var spawnedObject = GetPooledPobject<T>(id).Get();
            if (spawnedObject is not null)
            {
                var localScale = spawnedObject.transform.localScale;
                spawnedObject.transform.position = position ?? spawnedObject.transform.position;
                spawnedObject.transform.SetParent(parent);
                spawnedObject.transform.localScale = localScale;
            }
            else
            {
                Debug.LogWarning($"<color=red>Was not possible get {objectID} addressable</color>");
            }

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
            if (prefab is null) 
            {
                Debug.LogWarning($"<color=red>Is not possible instantiate {id}</color>\n\n<color=yellow>There isn't any addressable with key {objectID} with component {typeof(T).Name}</color>");
                return null;
            }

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

        #region Spawn with Type as argument
        /// <summary>
        /// Creates a pool of objects of type T.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        private void CreatePool(Type type, PoolType id, string objectID, Transform parent)
        {
            if (!_poolDictionary.ContainsKey(id))
            {
                _poolDictionary.Add(id, new Dictionary<Type, IObjectPool<MonoBehaviour>> { { type, CreatePooledObject(type, id, objectID, parent) } });
            }
            else
            {
                if (!_poolDictionary[id].ContainsKey(type))
                {
                    _poolDictionary[id].Add(type, CreatePooledObject(type, id, objectID, parent));
                }
                else
                {
                    _poolDictionary[id][type] = CreatePooledObject(type, id, objectID, parent);
                }
            }
        }

        private ObjectPool<MonoBehaviour> CreatePooledObject(Type type, PoolType id, string objectID, Transform parent)
        {
            return new ObjectPool<MonoBehaviour>(
                     () => IntializePool(type, id, objectID, parent),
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
        public T Spawn<T>(Type type, PoolType id, string objectID, Vector3? position = null, Transform parent = null) where T : MonoBehaviour
        {
            // Check if the pool exists
            if (!_poolDictionary.ContainsKey(id) || !_poolDictionary[id].ContainsKey(type))
            {
                CreatePool(type, id, objectID, parent);
            }

            var spawnedObject = GetPooledPobject(type, id).Get();
            if (spawnedObject is not null)
            {
                var localScale = spawnedObject.transform.localScale;
                spawnedObject.transform.position = position ?? spawnedObject.transform.position;
                spawnedObject.transform.SetParent(parent);
                spawnedObject.transform.localScale = localScale;
            }
            else
            {
                Debug.LogWarning($"<color=red>Was not possible get {objectID} addressable</color>");
            }

            return spawnedObject as T;
        }

        /// <summary>
        /// Initializes an object pool.
        /// </summary>
        /// <param name="id">The identifier of the object pool</param>
        /// <typeparam name="T">The type of the objects that will be pooled</typeparam>
        /// <returns>A MonoBehaviour object</returns>
        private MonoBehaviour IntializePool(Type type, PoolType id, string objectID, Transform parent)
        {
            MonoBehaviour prefab = _assetsManager.LoadPrefab(type, objectID);
            if (prefab is null)
            {
                Debug.LogWarning($"<color=red>Is not possible instantiate {id}</color>\n\n<color=yellow>There isn't any addressable with key {objectID} with component {type.Name}</color>");
                return null;
            }

            MonoBehaviour objectBase = UnityEngine.Object.Instantiate(prefab, parent);

            if (objectBase.GetComponent<IPoolObject>() != null)
            {
                objectBase.GetComponent<IPoolObject>().SetPool(GetPooledPobject(type, id));
            }
            else
            {
                Debug.LogError($"This {id} is not an IPoolObject");
            }

            return objectBase;
        }

        private IObjectPool<MonoBehaviour> GetPooledPobject(Type T, PoolType id)
        {
            return _poolDictionary[id][T];
        }
        #endregion Spawn with Type as argument

        /// <summary>
        /// Takes an object from the pool.
        /// </summary>
        /// <param name="objectBase">The MonoBehaviour object to take from the pool</param>
        private void TakeFromPool(MonoBehaviour objectBase)
        {
            objectBase?.gameObject.SetActive(true);
        }

        /// <summary>
        /// Removes an object from the pool.
        /// </summary>
        /// <param name="objectBase">The MonoBehaviour object to remove from the pool</param>
        private void RemoveFromPool(MonoBehaviour objectBase)
        {
            objectBase?.gameObject.SetActive(false);
        }

        private void OnDestroyObject(MonoBehaviour obj)
        {
            if (obj is not null and { gameObject: not null }) 
            {
                UnityEngine.Object.Destroy(obj.gameObject);
            }
        }

        public void DestroyPools()
        {
            foreach (var pools in _poolDictionary.Values)
            {
                //Info: This method calls "OnDestroyObject" for all the objects in all pools
                foreach (var item in pools)
                {
                    item.Value.Clear();
                }
                pools.Clear();
            }
            _poolDictionary.Clear();
        }
    }

    public interface IPoolObject
    {
        protected IObjectPool<MonoBehaviour> MyPool { get; }
        public void SetPool(IObjectPool<MonoBehaviour> pool);
        public void Release();
    }

}