using _DiceTower.Scripts.Utilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace _DiceTower.Scripts.GameplayScripts {
    public class NPCController : MonoBehaviour, IPoolObject {
        private IObjectPool<GameObject> _myPool;
        IObjectPool<GameObject> IPoolObject.MyPool => throw new System.NotImplementedException();

        public void Release() {
            if (_myPool != null) {
                _myPool.Release(this.gameObject);
            } else {
                Debug.LogError($"This object {name} is not pooled");
                Destroy(this.gameObject);
            }
        }


        public void SetPool(IObjectPool<GameObject> pool) {
            _myPool = pool;
        }
    }
}
