using DiceTower;
using System;
using UnityEngine;

namespace DiceTowerNew {
    public class PVPRoomController : CombatControllerBase<PVPRoomData, PVPRoomUI>
    {
        public PVPRoomController(ClientMsgSender clientSender, Camera camera) : base(clientSender, camera)
        {
            
        }

        protected override bool IsPlayerWinner => throw new NotImplementedException();

        protected override void CheckPairsComparison() {
            throw new NotImplementedException();
        }

        protected override void InstanceEnemies(PVPRoomData roomData) {
            throw new NotImplementedException();
        }

        protected override void OnClosed() {
            throw new NotImplementedException();
        }

        protected override void OnRollDice() {
            throw new NotImplementedException();
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res) {
            throw new NotImplementedException();
        }

        protected override void SetEnemiesInteraction(bool enabled) {
            throw new NotImplementedException();
        }
    }
}
