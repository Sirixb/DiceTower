using UnityEngine;

namespace DiceTower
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
        /// <summary>
        /// Initialize() method is used to add the appropriate request handler depending on the value of the isServerless property. 
        /// It adds a LocalRequestHandler if the isServerless value is 'true' or a ServerRequestHandler if the value is 'false'.
        /// </summary>
        private void Initialize()
        {
            if (GetComponent<IRequestHandler>() != null) return;
            if (isServerless)
            {
                if(GetComponent<LocalRequestHandler_old>() == null)
                gameObject.AddComponent<LocalRequestHandler_old>();
                Debug.Log("THIS IS IN SERVERLESS TESTING MODE");
            }
            else
            {
                gameObject.AddComponent<ServerRequestHandler>();
            }
        }
    }
}