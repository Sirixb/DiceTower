using UnityEngine;

namespace DiceTowerNew
{
	public class TreasureRoomUI : RoomUIBase
	{
		[SerializeField] private RouletteController _rouletteController;
		[SerializeField] private TreasureActivityResultUIControl _treasureResult;

		public TreasureActivityResultUIControl TreasureResult => _treasureResult;
		public RouletteController RouletteController => _rouletteController;
		
		
		public override IActivityResultUIControlBase ResultControl => _treasureResult;

		public override void OnInitialize()
		{
			 _treasureResult.gameObject.SetActive(false);
        }
	}
}