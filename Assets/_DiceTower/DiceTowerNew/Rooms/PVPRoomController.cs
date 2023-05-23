using System;
using UnityEngine;

namespace DiceTowerNew
{
	public class PVPRoomController : RoomBase<PVPRoomData, PVPRoomUI>
	{
		private ClientMsgSender clientSender;
		private Camera camera;
 
		private PlayerRunData _playerRunData;
		public PVPRoomController(ClientMsgSender clientSender, Camera camera)
		{
			this.clientSender = clientSender;
			this.camera = camera;
		}
		protected override void OnClosed()
		{
		}

		protected override void OnInitialized(PlayerRunData runData, PVPRoomData data)
		{
		}
		
	}
}