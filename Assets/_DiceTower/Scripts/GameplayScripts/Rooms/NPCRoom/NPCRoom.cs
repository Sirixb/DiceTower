using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.Utilities;
using Timba.Patterns;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    /// <summary>
    /// Room that contains an NPC character, which presents you with various dialogues that will affect your progress in one way or another
    /// </summary>
    public class NPCRoom : DiceRoomController
    {
        [SerializeField] private Transform npcParent;
        [SerializeField] private NPCUI npcUI;

        private NPCController m_npcInstance;

        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);

//            m_npcInstance = _poolManager.Spawn<NPCController>(roomData.NpcData.ID, npcParent.position, npcParent);

            Victory();
        }

        void OnTakeDecision(NPCDecision _npcDecision)
        {
            switch (_npcDecision)
            {
                case NPCDecision.Leave:
                    LeaveRoom();
                    break;
                case NPCDecision.HelpNPC:
                    HelpNPC();
                    break;
                case NPCDecision.HurtNPC:
                    HurtNPC();
                    break;
                case NPCDecision.ChallengeNPC:
                    ChallengeNPC();
                    break;
            }

            void LeaveRoom() => Victory();

            void HelpNPC()
            {
            }

            void HurtNPC()
            {
            }

            // TODO: set npc stats like an enemy if the route chosen was hurt him
            void ChallengeNPC()
            {
            }
        }

        // UNNECESARY FUNCTION IN SUBCLASS (esto porque acto seguido de aceptar, inicia el combate; pero, en este caso, es un minijuego)
        public override void AcceptBet(bool isAccepted) => throw new System.NotImplementedException();

        // UNNECESARY FUNCTION IN SUBCLASS (?) (No se que hace pero tiene relación con la batalla)
        public override void Calculate(List<int> ints) => throw new System.NotImplementedException();

        // UNNECESARY FUNCTION IN SUBCLASS
        public override int GetEnemiesAmount() => throw new System.NotImplementedException();
    }
}