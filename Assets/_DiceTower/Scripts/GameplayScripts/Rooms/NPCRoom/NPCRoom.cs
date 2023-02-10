using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using PixelCrushers.DialogueSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using Random = UnityEngine.Random;

namespace _DiceTower.Scripts.GameplayScripts {
    /// <summary>
    /// Room that contains an NPC character, which presents you with various dialogues 
    /// that will affect your progress in one way or another
    /// </summary>
    public class NPCRoom : DiceRoomController, IMinigame {
        [SerializeField] private Transform npcParent;
        [SerializeField] private NPCUI npcUI;
        private NPCController m_npcInstance;

        public MinigameData MinigameData => _roomData.MinigameData;
        public MinigameController MinigameController { get; set; }


        protected override void Awake() {
            base.Awake();

            // Register the function to be used by the Conversation like a event (referenced into a asset not gameObject)
            Lua.RegisterFunction(
                nameof(OnTakeDecision),
                this,
                SymbolExtensions.GetMethodInfo(() => OnTakeDecision(0)));
        }

        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex) {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            _uiHandler.ShowView("NPC");

            if (m_npcInstance != null) m_npcInstance.Release();
            m_npcInstance = _poolManager.Spawn<NPCController>(roomData.NpcData.npcID, npcParent.position, npcParent);

            var conversationTitle = roomData.NpcData.conversationsModels
                ?.Select(x => x.title)
                ?.ToArray()?[Random.Range(0, roomData.NpcData.conversationsModels.Length)];

            npcUI.ShowDialogueTitle(conversationTitle);

            // Start the conversation when the data is received
            DialogueManager.StartConversation(conversationTitle);
        }

        /// <summary>
        /// DON'T MODIFY THE NAME [OnTakeDecision]; this will used by a one CustomLuaFunctionInfo to link the function name
        /// Make an action according the decision taked
        /// </summary>
        /// <param name="_npcDecisionValue"> This is Single value represents some NPCDecision </param>
        public void OnTakeDecision(double _npcDecisionValue) {
            var decisions = (NPCDecision[])Enum.GetValues(typeof(NPCDecision));
            var npcDecision = decisions.FirstOrDefault(x => (int)x == _npcDecisionValue);

            if (npcDecision != default) {
                Debug.Log($"<color=magenta>Choose <b>{npcDecision}</b> decision</color>");

                // Make a request to process the NPC decision
                _requestHandler.SendRequest<NPCResponse>(
                        "NpcRequest",
                        new Dictionary<string, object>() { ["NPCDecision"] = npcDecision },
                        _npcResponse => {
                            if (_npcResponse.response.responseState == ResponseState.Success) {
                                // Add and alert when receive something
                                DialogueManager.ShowAlert(npcDecision switch {
                                    // HelpNPC TODO: make switch or some type of selection when use items
                                    NPCDecision.HelpNPC => $"<b>+{_npcResponse.coinsObtained}</b> coins",
                                    NPCDecision.HurtNPC => $"<b>+{_npcResponse.coinsObtained}</b> coins",
                                    _ => null
                                }, 3);

                                // Subscribe a callback when the DialogueSystem is closed
                                DialogueManager.conversationController.OnClose +=
                                    npcDecision switch {
                                        NPCDecision.Leave => Victory,
                                        NPCDecision.HelpNPC => Victory,
                                        NPCDecision.HurtNPC => Victory,
                                        NPCDecision.ChallengeNPC => ChallengeNPC,
                                        _ => null
                                    };
                            } else Debug.LogWarning(_npcResponse.response.message);

                            #region OnTakeDecision - Internal
                            void ChallengeNPC() {
                                StartMinigame();
                            }
                            #endregion OnTakeDecision - Internal
                        });
            }
            // Make request call to set values according the selected NPCDecision
            else Debug.LogWarning($"<color=red>Couldn't get the {nameof(NPCDecision)} enum of value {_npcDecisionValue}");

        }

        public void StartMinigame() {
            MinigameController?.OpenView();
            SetBet();
        }

        public void GoToNextRoom() => Victory();

        // UNNECESARY FUNCTION IN SUBCLASS (esto porque acto seguido de aceptar, inicia el combate; pero, en este caso, es un minijuego)
        protected override void AcceptBet(bool isAccepted) => throw new System.NotImplementedException();

        // UNNECESARY FUNCTION IN SUBCLASS (?) (No se que hace pero tiene relación con la batalla)
        public override void Calculate(List<int> ints) => throw new System.NotImplementedException();

        // UNNECESARY FUNCTION IN SUBCLASS
        public override int GetEnemiesAmount() => throw new System.NotImplementedException();

       
    }
}