using System;
using UnityEngine;

namespace _DiceTower.Scripts.Networking
{
    public class RequestHandler : MonoBehaviour, IService
    {
        // Start is called before the first frame update
        void Start()
        {
        }

        public bool IsReady()
        {
            throw new System.NotImplementedException();
        }

        public void MakeRequest(Action startBattleCallback)
        {
            startBattleCallback?.Invoke();
        }
    }
}