using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using PixelCrushers.DialogueSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.Response;
using Random = UnityEngine.Random;

namespace _DiceTower.Scripts.GameplayScripts.Rooms {
    /// <summary>
    /// Room that contains an NPC character, which presents you with various dialogues 
    /// that will affect your progress in one way or another
    /// </summary>
    public class NPCRoom : AbstractRoom, IMinigame {
        [SerializeField] private Transform npcParent;
        [SerializeField] private NPCUI npcUI;
        private NPCController m_npcInstance;

        public MinigameData MinigameData => _roomData.MinigameData;
        public MinigameController MinigameController { get; set; }
        public IMinigame IMinigame { get; set; }

        protected override void Awake() {
            base.Awake();

            // Register the function to be used by the Conversation like a event (referenced into a asset not gameObject)
            Lua.RegisterFunction(
                nameof(OnTakeDecision),
                this,
                SymbolExtensions.GetMethodInfo(() => OnTakeDecision(0)));
        }

        /// <summary> Sets the room with the data provided </summary>
        /// <param name="roomData">Data of the room</param>
        /// <param name="playerData">Data of the player</param>
        /// <param name="floor">Floor in which the room is located</param>
        /// <param name="roomIndex">Index of the room</param>
        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex) {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            _uiHandler.ShowView("NPC");

            if (m_npcInstance != null) m_npcInstance.Release();
            m_npcInstance = _poolManager.Spawn<NPCController>(roomData.NpcData.npcID, npcParent.position, npcParent);
        }

        public override void PlayRoom() {
            var conversationTitle = _roomData.NpcData.conversationsModels
                ?.Select(x => x.title)
                ?.ToArray()?[Random.Range(0, _roomData.NpcData.conversationsModels.Length)];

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
                            if (_npcResponse.responseState == ResponseState.Success) {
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
                                        NPCDecision.Leave => CompleteRoom,
                                        NPCDecision.HelpNPC => CompleteRoom,
                                        NPCDecision.HurtNPC => CompleteRoom,
                                        NPCDecision.ChallengeNPC => () => IMinigame.StartMinigame(),
                                        _ => null
                                    };
                            } 
                            else Debug.LogWarning(_npcResponse.message);
                        });
            }
            // Make request call to set values according the selected NPCDecision
            else Debug.LogWarning($"<color=red>Couldn't get the {nameof(NPCDecision)} enum of value {_npcDecisionValue}");
        }

        /// <summary> [IMinigame Function] Function invoked when the minigame Starts </summary>
        public void OnStartMinigame() => SetBet();

        /// <summary> [IMinigame Function] Moves to the next room </summary>
        public void GoToNextRoom() => CompleteRoom();

        // UNNECESARY FUNCTION IN SUBCLASS (esto porque acto seguido de aceptar, inicia el combate; pero, en este caso, es un minijuego)
        protected override void AcceptBet(bool isAccepted) => throw new System.NotImplementedException();
    }
}