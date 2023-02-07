using System.Collections;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts {
    public class NPCUI : MonoBehaviour {
        [SerializeField] private TMP_Text dialogueTitle;
        [SerializeField] private float titleFadeDuration = 3;

        public void ShowDialogueTitle(string _title) {
            dialogueTitle.alpha = 255;
            dialogueTitle.text = _title;
            StartCoroutine(FadeTitle());

            IEnumerator FadeTitle(){
                var timeTranscurred = 0f;
                while (timeTranscurred < titleFadeDuration) {
                    dialogueTitle.alpha = Mathf.Lerp(
                        timeTranscurred,
                        0,
                        timeTranscurred != 0 ? timeTranscurred / titleFadeDuration : 0);
                    yield return new WaitForEndOfFrame();
                    timeTranscurred += Time.deltaTime;
                }
            }
        }
    }
}