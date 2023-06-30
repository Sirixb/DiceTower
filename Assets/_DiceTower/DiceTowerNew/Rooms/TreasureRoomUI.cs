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

		[SerializeField] PersistentTopUIManager persistentTopUIManager;

		public void ChangeTitle(string name)
        {
            if (persistentTopUIManager == null)
            {
				persistentTopUIManager = FindObjectOfType<PersistentTopUIManager>(true);
            }
			persistentTopUIManager?.ChangeTitle(name);
		}
	}
}