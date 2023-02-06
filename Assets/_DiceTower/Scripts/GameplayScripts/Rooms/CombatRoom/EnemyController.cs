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

        // Start is called before the first frame update
        public void SetEnemy(EnemyData enemyData)
        {
            CurrentEnemyData = new EnemyData();
            CurrentEnemyData = (EnemyData)enemyData.Clone();
            CurrentEnemyData.stats = (Stats)enemyData.stats.Clone();
        }


        public void SetPool(IObjectPool<MonoBehaviour> pool)
        {
            _myPool = pool;
        }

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