using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Doozy;

namespace _DiceTower.Scripts.GameplayScripts { 
    public class NPCUI : MonoBehaviour {
        public TMP_Text dialogueTitle;

        public void ShowDialogueTitle(string _title) {
            dialogueTitle.text = _title;

            // TODO: make fade effect to the title
        }
    }
}