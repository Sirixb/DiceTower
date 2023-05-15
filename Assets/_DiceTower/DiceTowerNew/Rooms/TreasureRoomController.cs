using UnityEngine;
using UnityEngine.Events;
using EasyUI.PickerWheelUI;

namespace DiceTowerNew
{
	public class TreasureRoomController : RoomBase<TreasureRoomData, TreasureRoomUI>
	{
		private ClientMsgSender clientSender;
		private Camera camera;

		private PlayerRunData _playerRunData;
		private UnityAction<WheelPiece> onSpinEndEventInController;
		public TreasureRoomController(ClientMsgSender clientSender, Camera camera)
		{
			this.clientSender = clientSender;
			this.camera = camera;
		}



		protected override void OnInitialized(PlayerRunData playerRunData, TreasureRoomData data)
		{
			Debug.Log("Treasure Room");

			_playerRunData = playerRunData;

			RoomUI.RouletteController.onSpinEndEventResult += CheckRoomActivityStatus;

		}


		private void CheckRoomActivityStatus(WheelPiece prize)
		{

			Debug.Log("Check Result" + prize.Label + prize.Amount);

			OnRoomActivityFinished.Invoke(new TreasureRoomResultInfo()
			{
				IsPlayerWin = true,
				label = prize.Label,
				RewardWon =  new RewardInfo{ Amount = prize.Amount, Type = prize.rewardType, EnumValue = prize.rewardIndex} 
			});

		}

		protected override void OnClosed()
		{
			Debug.Log("Treasure Room Close");
			RoomUI.RouletteController.onSpinEndEventResult -= CheckRoomActivityStatus;
		}

	}
}