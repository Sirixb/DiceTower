using UnityEngine;

namespace DiceTowerNew
{
	public class TreasureRoomUI : RoomUIBase
	{
		[SerializeField] private RouletteController rouletteController;

		public RouletteController RouletteController => rouletteController;
		
		
		public override IActivityResultUIControlBase ResultControl => throw new System.NotImplementedException();

		public override void OnInitialize()
		{
			
		
		}
	}
}