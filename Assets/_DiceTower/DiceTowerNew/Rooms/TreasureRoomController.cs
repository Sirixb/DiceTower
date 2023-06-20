using UnityEngine;
using UnityEngine.Events;
using EasyUI.PickerWheelUI;

namespace DiceTowerNew
{
	public class TreasureRoomController : RoomBase<TreasureRoomData, TreasureRoomUI>
	{
		private ClientMsgSender clientSender;
		private Camera camera;
		private GameAssetsManager _assetManager;

		private PlayerRunData _playerRunData;
		private UnityAction<WheelPiece> onSpinEndEventInController;
		public TreasureRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager)
		{
			this.clientSender = clientSender;
			this.camera = camera;
			this._assetManager = assetManager;
		}

		protected override void OnInitialized(PlayerRunData playerRunData, TreasureRoomData data)
		{
			Debug.Log("Treasure Room");

			_playerRunData = playerRunData;

			RoomUI.RouletteController.onSpinEndEventResult += CheckRoomActivityStatus;
			RoomUI.TreasureResult.Init(clientSender,_assetManager);

		}

		private void CheckRoomActivityStatus(WheelPiece prize)
		{

			Debug.Log("Check Result" + prize.Label + prize.Amount);

			RewardInfo reward = null;
			if (prize.rewardType == RewardType.Currency)
			{
				reward = new CurrencyReward() { Amount= prize.Amount, Type = CurrencyType.CO };
			}
			else
			{
				reward = new EquipmentReward() { Type = EquipmentType.Sword, Value = (SwordEquipment)2 };
			}

			OnRoomActivityFinished.Invoke(new TreasureRoomActivityResult()
			{
				ActivityResultType = ActivityResultType.PlayerVictory,
				Rewards = new RewardInfo[] { reward },
				Label = prize.Label,
				Icon = prize.Icon
			});

		}

		protected override void OnClosed()
		{
			Debug.Log("Treasure Room Close");
			RoomUI.RouletteController.onSpinEndEventResult -= CheckRoomActivityStatus;
		}
	}
}