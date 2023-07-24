using System;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class NPCActivityResultUIControl : ActivityResultUIControlBase<NPCRoomResult>
	{
		[SerializeField] private NPCRoomResultUI _resultUI;
		[SerializeField] private NewEquipmentUI _resultUINewEquipment;

		private ClientMsgSender _sender;
		private GameAssetsManager _assetManager;
		private EquipmentReward equip;

		public void Init(ClientMsgSender sender, GameAssetsManager assetManager)
		{
			_sender = sender;
			_assetManager = assetManager;
		}

		protected override void ShowResult(NPCRoomResult info, Action onContinue)
        {
			if (info is not null and { Rewards: not null and { Length: > 0 } })
			{
				var reward = info.Rewards.ElementAt(0);

				if (reward is CurrencyReward)
				{
					var currency = (reward as CurrencyReward);
					Debug.Log("Reward: (Currency)" + currency.Type + ", Amount: " + currency.Amount);
					ShowFinalResult(info, onContinue);
				}
				else if (reward is EquipmentReward)
				{
					equip = (reward as EquipmentReward);
					Debug.Log("Reward: (Equipment)" + equip.Type + ", EnumValue: " + equip.Value + ", Index: " + equip.Value.EnumValue);

					_sender.ReqNewEquipment(equip.Type, equip.Value, (responseEquipment) =>
					{
						Debug.Log("Equipment type: " + responseEquipment.CurrentEquipment.EquipmentType + " Equipment value: " + responseEquipment.CurrentEquipment.EquipValue.Name);

						var spriteContainer = Consts.IDs.Sprite.RewardIconsContainer;

						var currentEquipmentType = responseEquipment.CurrentEquipment.EquipmentType.ToString();
						var currentEquipmentName = responseEquipment.CurrentEquipment.EquipValue.Name.ToString();
						var iconCurrentEquipment = _assetManager.LoadSprite(spriteContainer, currentEquipmentType + "_" + currentEquipmentName);


						var rewardEquipmentType = responseEquipment.EquipmentReward.Type.ToString();
						var rewardEquipmentName = responseEquipment.EquipmentReward.Value.Name.ToString();
						var iconNewEquipment = _assetManager.LoadSprite(spriteContainer, rewardEquipmentType + "_" + rewardEquipmentName);

						var playerCurrentEquipment = responseEquipment.CurrentPlayerEquipment;

						_resultUINewEquipment.ShowPopUp(iconNewEquipment, responseEquipment.EquipmentReward, iconCurrentEquipment, responseEquipment.CurrentEquipment /*,  playerCurrentEquipment */);
						_resultUINewEquipment.OnEquip = () => SetEquip(info, onContinue); ;
						_resultUINewEquipment.OnDiscard = () => DiscardEquip(info, onContinue);
						_resultUINewEquipment.ShowToolTip(playerCurrentEquipment, spriteContainer, _assetManager);

					});
				}
			}
			else //No bet
			{
				ShowFinalResult(info, onContinue);
			}

			_resultUI.SetRoomResult(info.ActivityResultType, info.CoinsUpdated, info.MinigameResult);
            _resultUI.SetBetCoins(info.CoinsUpdated, info.Bet is not null);
			//_resultUI.SetCoinResult(info.CoinsUpdated, info.RoomStartingCoins, info.CoinsPurse, info.Rewards?.Select(x => x as EquipmentReward/*and { IsEquip: true }*/)?.FirstOrDefault()?.Type, info.IsBankrupt);
			_resultUI.SetCoinResult(
				info.CoinsUpdated, info.RoomStartingCoins,info.CoinsPurse, info.Rewards?.Select(x => x as EquipmentReward/*and { IsEquip: true }*/)?.FirstOrDefault()?.Type, info.IsBankrupt,
                info.Rewards?.Where(x => x is EquipmentReward /*and { IsEquip: true }*/)?.ToArray(),
				_assetManager);
			_resultUI.SetCoinPurseTotal(info.CoinsUpdated);
            _resultUI.SetHealthValue(info.CurrentLife, info.PlayerMaxLife);
			_resultUI.OnContinue = () =>
			{
				onContinue();
			};


			//play sound win and loss:
			if(info.CoinsUpdated > 0)
            {
				AudioManager.PlaySound(Consts.IDs.Audio.UIClip.BigPopupWindow);
			}
			else
            {
				AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_RoomCompletedLoss);
			}
		}

		private void ShowFinalResult(NPCRoomResult info, Action onContinue)
		{
			_resultUINewEquipment.HidePopUp();
			base.ShowResult(info, onContinue);
		}

		public void SetEquip(NPCRoomResult info, Action onContinue)
		{
			ShowFinalResult(info, onContinue);
			equip.IsEquip = true;
		}
		public void DiscardEquip(NPCRoomResult info, Action onContinue)
		{
			ShowFinalResult(info, onContinue);
			equip.IsEquip = false;
		}
	}
}