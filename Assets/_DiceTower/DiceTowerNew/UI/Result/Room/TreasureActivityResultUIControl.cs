using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
	public class TreasureActivityResultUIControl : ActivityResultUIControlBase<TreasureRoomActivityResult>
	{
		[SerializeField] private TreasureRoomResultUI _resultUI;
		[SerializeField] private NewEquipmentUI _resultUINewEquipment;
		private ClientMsgSender _sender;
		private GameAssetsManager _assetManager;
		private EquipmentReward _equipmentReward;
		private int amount;

		public void Init(ClientMsgSender sender, GameAssetsManager assetManager)
		{
			_sender = sender;
			_assetManager = assetManager;
		}

		public override void ShowResult(TreasureRoomActivityResult info, Action onContinue)
		{
			base.ShowResult(info, onContinue);


			RewardInfo rewardInfo = info.Rewards[0];
			if (rewardInfo is CurrencyReward currencyReward)
			{
				amount = currencyReward.Amount;
				_resultUI.OnContinue = onContinue;
			}
			else if (rewardInfo is EquipmentReward equipmentReward)
			{
				amount = 1;
				_equipmentReward = (EquipmentReward)rewardInfo;

				_sender.ReqNewEquipment(_equipmentReward.Type, _equipmentReward.Value, (EquipmentBDInfo) =>
							{
								// Debug.Log("Equipment type: " + EquipmentBDInfo.CurrentSwordEquipment.EquipmentType + " Equipment value: " + EquipmentBDInfo.CurrentSwordEquipment.EquipValue.Name);

								var spriteContainer = Consts.IDs.Sprite.UpgradeIconsContainer;

								var currentEquipmentType = EquipmentBDInfo.CurrentSwordEquipment.EquipmentType.ToString();
								var currentEquipmentName = EquipmentBDInfo.CurrentSwordEquipment.EquipValue.Name.ToString();
								var iconCurrentEquipment = _assetManager.LoadSprite(spriteContainer, currentEquipmentType + "_" + currentEquipmentName);


								var rewardEquipmentType = EquipmentBDInfo.EquipmentReward.Type.ToString();
								var rewardEquipmentName = EquipmentBDInfo.EquipmentReward.Value.Name.ToString();
								var iconNewEquipment = _assetManager.LoadSprite(spriteContainer, rewardEquipmentType + "_" + rewardEquipmentName);

								var playerCurrentEquipment = EquipmentBDInfo.playerCurrentEquipment;


								for (int i = 0; i < playerCurrentEquipment.Count; i++)
								{
									var equipmentType = playerCurrentEquipment[i].EquipmentType.ToString();
									var equipmentName = playerCurrentEquipment[i].EquipValue.Name.ToString();
									_resultUINewEquipment._Icons[i].sprite = _assetManager.LoadSprite(spriteContainer, equipmentType + "_" + equipmentName);
								}

								_resultUI.OnContinue = () => _resultUINewEquipment.ShowPopUp(iconNewEquipment, EquipmentBDInfo.EquipmentReward, iconCurrentEquipment, EquipmentBDInfo.CurrentSwordEquipment/*,  playerCurrentEquipment */);
							});
						_sender.ReqAddCurrency(CurrencyType.CO, 100, (msg) =>
						{
							Debug.LogWarning("Delete only for test");
						});

				_resultUINewEquipment.OnEquip = () => SetEquip(onContinue); ;
				_resultUINewEquipment.OnDiscard = () => DiscardEquip(onContinue);
			}
			else
			{
				Debug.LogError("Unknown reward type!");
			}

			_resultUI.SetLabel(amount > 1 ? "You won " + '"' + info.Label + '"' : "You won a " + '"' + info.Label + '"');
			_resultUI.SetAmount(amount);
			_resultUI.SetIcon(info.Icon);
		}

		public void SetEquip(Action onContinue)
		{
			_equipmentReward.IsEquip = true;
			onContinue();
		}
		public void DiscardEquip(Action onContinue)
		{
			_equipmentReward.IsEquip = false;
			onContinue();
		}

	}
}
