using _DiceTower.Scripts.Utilities;
using UnityEngine;
using UnityEngine.Pool;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class NPCController : MonoBehaviour, IPoolObject
    {
        private IObjectPool<MonoBehaviour> _myPool;
        IObjectPool<MonoBehaviour> IPoolObject.MyPool => _myPool;

        /// <summary> Sets the pool of the NPCController </summary>
        /// <param name="pool"> The pool of the NPCController </param>
        public void SetPool(IObjectPool<MonoBehaviour> pool) => _myPool = pool;

        /// <summary> Own NPCController release function that release the NPC pool </summary>
        public void Release()
        {
            if (_myPool != null) _myPool.Release(this);
            else
            {
                Debug.LogError($"This object {name} is not pooled");
                Destroy(this.gameObject);
            }
        }
    }
}