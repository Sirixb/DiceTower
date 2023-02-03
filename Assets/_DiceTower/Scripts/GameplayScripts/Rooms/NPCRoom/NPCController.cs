using _DiceTower.Scripts.Utilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace _DiceTower.Scripts.GameplayScripts {
    public class NPCController : MonoBehaviour, IPoolObject {
        IObjectPool<MonoBehaviour> IPoolObject.MyPool => throw new System.NotImplementedException();

        public void SetPool(IObjectPool<MonoBehaviour> pool)
        {
            throw new System.NotImplementedException();
        }

        public void Release() {
            throw new System.NotImplementedException();
        }
    }
}
