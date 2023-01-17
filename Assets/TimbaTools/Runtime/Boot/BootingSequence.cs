using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Timba.Boot {

    /// <summary>
    /// Load an array of scenes in order. Waits until each scene signals that the next one should be loaded
    /// </summary>
    public class BootingSequence : MonoBehaviour {
        public BootingSequenceItem[] items;
        private bool loadNextScene;

        IEnumerator Start() {
            yield return new WaitUntil(() => loadNextScene);
            DontDestroyOnLoad(this.gameObject);

            for (int i = 0; i < items.Length; i++) {
                // Load scene only if the item platform flags include the current platform
                if (items[i].platform.HasFlag(BuildSettingsManager.GetInstance.GetSettings.platform)) {
                    SceneManager.LoadScene(items[i].sceneName);
                    Debug.LogFormat("Booting sequence::Loading scene: {0}", items[i].sceneName);

                    // Destroy after loading the last scene in the sequence
                    if (i == items.Length - 1) {
                        Destroy(this.gameObject);
                    }

                    // Wait for the current scene to signal that it finished
                    yield return new WaitUntil(() => loadNextScene);
                    loadNextScene = false;
                }
            }
        }

        public void LoadNextScene() {
            loadNextScene = true;
        }
    }
}