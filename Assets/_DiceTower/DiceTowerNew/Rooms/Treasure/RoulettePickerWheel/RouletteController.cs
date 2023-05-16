using UnityEngine;
using EasyUI.PickerWheelUI;
using UnityEngine.UI;
using UnityEngine.Events;

namespace DiceTowerNew
{
	public class RouletteController : MonoBehaviour
	{
		[SerializeField] private Button uiSpinButton;
		// [SerializeField] private Text uiSpinButtonText;
		[SerializeField] private PickerWheel pickerWheel;
		[SerializeField] private GameObject tittleRoulette;
		[SerializeField] private GameObject Roulette;


		private GameplayManager gameplayManager;

		public UnityAction<WheelPiece> onSpinEndEventResult;
		private WheelPiece wheelPieceResult;

		
		private void Start()
		{
			uiSpinButton.onClick.AddListener(() =>
			{

				uiSpinButton.interactable = false;
				uiSpinButton.gameObject.SetActive(false);
				tittleRoulette.SetActive(false);
				// uiSpinButtonText.text = "Spinning";

				pickerWheel.OnSpinEnd(wheelPiece =>
						 {
							 
							 Debug.Log(
											  @" <b>Index:</b> " + wheelPiece.Index + "           <b>Label:</b> " + wheelPiece.Label
											  + "\n <b>Amount:</b> " + wheelPiece.Amount + "      <b>Chance:</b> " + wheelPiece.Chance + "%"
									  );
							

							//  gameplayManager= GameObject.Find("Gameplay").GetComponent<GameplayManager>();
							//  gameplayManager.OnContinueTreasure();

							//  uiSpinButton.interactable = true;
							//  uiSpinButtonText.text = "Spin";
							
							 if(onSpinEndEventResult!=null)
							 onSpinEndEventResult.Invoke(wheelPiece);
							Roulette.SetActive(false);
						 });

				pickerWheel.Spin();

			});
		}
	}
}
