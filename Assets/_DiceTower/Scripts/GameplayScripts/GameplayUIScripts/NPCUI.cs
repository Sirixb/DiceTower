using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts {
    public class NPCUI : MonoBehaviour {
        [SerializeField] private TMP_Text dialogueTitle;
        [SerializeField] private float titleFadeDuration = 3;

        /// <summary>
        /// Shows the dialogue title.
        /// </summary>
        /// <param name="_title">Title of the dialogue.</param>
        public void ShowDialogueTitle(string _title) =>
            dialogueTitle.LinealFade(_title, _displayTime: titleFadeDuration);
    }
}