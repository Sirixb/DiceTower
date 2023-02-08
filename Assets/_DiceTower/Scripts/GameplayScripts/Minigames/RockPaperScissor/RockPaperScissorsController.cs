using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static _DiceTower.Scripts.DataClasses.MinigameData;
using Random = UnityEngine.Random;

namespace _DiceTower.Scripts.GameplayScripts {
    public class RockPaperScissorsController : MinigameController {
        [SerializeField] private RockPaperScissorUI m_rockPaperScissorUI;

        private RockPaperScissorModel m_rockPaperScissorModel;
        public int victoryCounter, DefeatedCounter, tieCounter;
        public int npcRPSCounter;
        public int playerRPSCounter;

        // Testing Only
        [ShowInInspector] private RockPaperScissors npcResult, playerResult;


#if UNITY_EDITOR
        private void Update() {
            if (Input.GetKeyDown(KeyCode.Alpha1)) {
                playerRPSCounter = 0;
                NPC();
                playerResult = RockPaperScissors.rock;
                CalculteMatchResult();
            }
            if (Input.GetKeyDown(KeyCode.Alpha2)) {
                playerRPSCounter = 1;
                NPC();
                playerResult = RockPaperScissors.paper;
                CalculteMatchResult();
            }
            if (Input.GetKeyDown(KeyCode.Alpha3)) {
                playerRPSCounter = 2;
                NPC();
                playerResult = RockPaperScissors.scissors;
                CalculteMatchResult();
            }
        }
#endif

        public override void SetMinigame(MinigameData _minigameData) {
            base.SetMinigame(_minigameData);

            m_rockPaperScissorModel = _minigameData.rockPaperScissorModel;
        }


        public void CalculteMatchResult() {
            if (npcRPSCounter == playerRPSCounter) {
                tieCounter += 1;
                Debug.Log("tie");
            } else if (AddYSubstract(npcRPSCounter, 1) == playerRPSCounter) {

                victoryCounter += 1;
                Debug.Log("victory");

            } else if (AddYSubstract(npcRPSCounter, -1) == playerRPSCounter) {

                DefeatedCounter += 1;
                Debug.Log("Defeated");
            }
        }

        public int AddYSubstract(int value, int addition) {
            value = value + addition;
            if (value > 2) {
                value = 0;
            }
            if (value < 0) {
                value = 2;
            }
            return value;
        }
        public void SetPlayer(int result) {
            playerRPSCounter = result;
            playerResult = (RockPaperScissors)result;
            StartCoroutine(m_rockPaperScissorUI.Contar(m_rockPaperScissorModel.duration, npcRPSCounter));
            NPC();
            CalculteMatchResult();
        }
        public void NPC() {
            npcRPSCounter = Random.Range(0, 3);
            m_rockPaperScissorUI.SetNPCSSprite(npcRPSCounter);
            npcResult = (RockPaperScissors)npcRPSCounter;
        }
    }
}