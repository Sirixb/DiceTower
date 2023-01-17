using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Timba.SceneNavigation {
    public class SimpleNavigation : MonoBehaviour, INavigation  {
        private Stack<string> history;
        private string currentSceneAddress;
        private bool isReady;

        private void Awake() {
            history = new Stack<string>();
            // TODO: found no way of getting the actual address of the currently loaded scene
            currentSceneAddress = "Scenes/"+SceneManager.GetActiveScene().name;
            isReady = true;
        }

        public AsyncOperationHandle<SceneInstance> GoTo(string sceneAddress, bool saveHistory = true) {
            if (saveHistory) {
                history.Push(currentSceneAddress);
            }
            currentSceneAddress = sceneAddress;
            return Addressables.LoadSceneAsync(sceneAddress, LoadSceneMode.Single);
        }

        /// <summary>
        /// TODO: avoid storing multiple cycles
        /// </summary>
        public void Back() {
            if(history.Count > 0) {
                string previousAdddress = history.Pop();
                GoTo(previousAdddress);
            } else {
                Debug.LogWarning("Navigation history is empty. Can't go back");
            }
        }

        public bool IsReady() {
            return isReady;
        }

        public Stack<string> GetHistory() {
            return history;
        }

        public void Quit() {
            Application.Quit();
        }
    }
}
