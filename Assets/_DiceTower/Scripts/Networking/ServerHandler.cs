using System;
using _DiceTower.Scripts.Networking;
using UnityEngine;

namespace _DiceTower.Scripts.Testing
{
    public class ServerHandler : MonoBehaviour
    {
        public static ServerHandler Instance = null;

        [SerializeField] private bool isServerless;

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

            DontDestroyOnLoad(this.gameObject);
            Initialize();
        }

        private void Initialize()
        {
            if (GetComponent<IRequestHandler>() != null) return;
            if (isServerless)
            {
                gameObject.AddComponent<LocalRequestHandler>();
                Debug.Log("THIS IS IN SERVERLESS TESTING MODE");
            }
            else
            {
                gameObject.AddComponent<ServerRequestHandler>();
            }
        }
    }
}