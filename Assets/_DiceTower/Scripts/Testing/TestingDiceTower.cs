using UnityEngine;

namespace _DiceTower.Scripts.Testing
{
    public class TestingDiceTower : MonoBehaviour
    {
        public static TestingDiceTower Instance = null;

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
        }
        
        public bool isServerLess;
    }
}