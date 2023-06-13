using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class BossRoomController : CombatControllerBase<WarlockBossRoomData, BossRoomUI>
    {
        public BossRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager gameAssetsManager) : base(clientSender, camera, gameAssetsManager)
        {

        }

        protected override void CheckPairsComparison()
        {

        }

        protected override void InstanceEnemy(WarlockBossRoomData roomData)
        {
            var instantiateEnemy = RoomUI.InstantiateEnemy(roomData);

        }

        protected override void OnBetAccept(bool accepted)
        {

        }

        protected override void OnClosed()
        {

        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res)
        {

        }

        protected override void SetEnemiesInteraction(bool enabled)
        {

        }
    }
}
