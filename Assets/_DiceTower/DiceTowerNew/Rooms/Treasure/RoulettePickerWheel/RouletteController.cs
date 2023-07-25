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

		public UnityAction<WheelPiece> onSpinEndEventResult;
		
		public void Init(WheelPiece[] wheelPieces)
		{
            pickerWheel.Init(wheelPieces);

            uiSpinButton.onClick.AddListener(() =>
			{
				uiSpinButton.interactable = false;
				uiSpinButton.gameObject.SetActive(false);
				tittleRoulette.SetActive(false);
				AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_Roulette_Start_01);
				// uiSpinButtonText.text = "Spinning";

				pickerWheel.OnSpinEnd(wheelPiece =>
						 {
							 
							 Debug.Log(
											  @" <b>Index:</b> " + wheelPiece.Index + "           <b>Label:</b> " + wheelPiece.Label
											  + "\n <b>Amount:</b> " + wheelPiece.Data.Amount + "      <b>Chance:</b> " + wheelPiece.Data.Chance + "%"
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
