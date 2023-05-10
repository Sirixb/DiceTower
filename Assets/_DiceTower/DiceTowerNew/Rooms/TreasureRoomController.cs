

using System;
using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew
{
	public class TreasureRoomController : RoomBase<TreasureRoomData, TreasureRoomUI>
	{
		private ClientMsgSender clientSender;
		private Camera camera;

		public TreasureRoomController(ClientMsgSender clientSender, Camera camera)
		{
			this.clientSender = clientSender;
			this.camera = camera;
		}

		protected override void OnInitialized(PlayerRunData playerRunData, TreasureRoomData data)
		{
			Debug.Log("Treasure Room");
			RoomUI.OnInitialized();
		}
		
		
		private void CheckRoomActivityStatus()
        {


            // OnRoomActivityFinished.Invoke(new CombatRoomResultInfo()
            // {
            //     IsPlayerWin = true,
            //     TotalCoins = _playerRunData.Coins,
            //     TotalLife = _playerRunData.Life,
            //     LostCoins = 0
            // });

        }
		
	}
}