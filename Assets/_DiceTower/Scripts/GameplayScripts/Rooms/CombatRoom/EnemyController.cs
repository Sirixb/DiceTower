using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.Utilities;
using UnityEngine;
using UnityEngine.Pool;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class EnemyController : MonoBehaviour, IPoolObject
    {
        public EnemyData CurrentEnemyData { get; private set; }
        private IObjectPool<MonoBehaviour> _myPool;
        IObjectPool<MonoBehaviour> IPoolObject.MyPool => _myPool;

        /// <summary>
        /// Sets the enemy data to the current enemy data.
        /// </summary>
        /// <param name="enemyData">The EnemyData to set.</param>
        public void SetEnemy(EnemyData enemyData)
        {
            CurrentEnemyData = new EnemyData();
            CurrentEnemyData = (EnemyData)enemyData.Clone();
            CurrentEnemyData.stats = (Stats)enemyData.stats.Clone();
        }

        /// <summary>
        /// Sets the object pool.
        /// </summary>
        /// <param name="pool">The IObjectPool to set.</param>
        public void SetPool(IObjectPool<MonoBehaviour> pool)
        {
            _myPool = pool;
        }
        /// <summary>
        /// Releases the object back into the pool.
        /// </summary>
        public void Release()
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