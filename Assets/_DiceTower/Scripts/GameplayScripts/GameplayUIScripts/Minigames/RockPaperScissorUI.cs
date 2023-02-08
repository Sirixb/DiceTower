using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts {
    public class RockPaperScissorUI : MonoBehaviour {
        public Sprite[] RPS;
        public Image npcImage;
        public PlayerOption[] m_playerChoiseButton;

        //private void Awake() {
        //    for (int i = 0; i < length; i++) {
        //        m_playerChoiseButton
        //    }
        //}
        public void SetNPCSSprite(int _index) {
            npcImage.sprite = RPS[_index];
        }


        public IEnumerator Contar(float seconds, int npcRPSCounter) {
            float speed = 0.1f;
            int Imageconter = 0;
            while (seconds > 0) {
                seconds -= speed;
                Imageconter++;
                if (Imageconter >= RPS.Length) {
                    Imageconter = 0;
                }
                SetNPCSSprite(Imageconter);
                yield return new WaitForSeconds(speed);
            }
            SetNPCSSprite(npcRPSCounter);
        }

        [Serializable]
        public class PlayerOption {
            [field: SerializeField] public Image OptionImage { get; private set; }
            [field: SerializeField] public Button OptionButton { get; private set; }
        }
    }
}