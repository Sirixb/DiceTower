using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
	public class CombatActivityResultUIControl : ActivityResultUIControlBase<CombatRoomResult>
	{
		[SerializeField] private CombatRoomResultUI _resultUI;
		[SerializeField] private NewEquipmentUI _resultUINewEquipment;

		// Dummy implementation
		[SerializeField] private GameObject _keyReward;

		private ClientMsgSender _sender;
		private GameAssetsManager _assetManager;
		private EquipmentReward equip;

		public void Init(ClientMsgSender sender, GameAssetsManager assetManager)
		{
			_sender = sender;
			_assetManager = assetManager;
		}

		protected override void ShowResult(CombatRoomResult info, Action onContinue)
		{
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_PopupWindow);

			// Dummy implementation
			if (_keyReward != null)
			{ 
				_keyReward?.SetActive(info is BossRoomResult ? info.ActivityResultType == ActivityResultType.PlayerVictory : false);
			}

            if (info.Rewards != null)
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

			_resultUI.SetWin(info.ActivityResultType is ActivityResultType.PlayerVictory, info.ActivityResultType is ActivityResultType.PlayerVictory ? info.CoinsObtained : info.LostCoins, info.Rewards?.Any(x => x is EquipmentReward /*and { IsEquip: true }*/) ?? false);
            _resultUI.SetBetCoins(info.Bet?.GetBet ?? info.RoomStartingCoins, info.Bet is not null);
            _resultUI.SetCoinResult(
				info.ActivityResultType is ActivityResultType.PlayerVictory ? info.CoinsObtained : info.LostCoins, 
                info.Rewards?.Any(x => x is EquipmentReward /*and { IsEquip: true }*/) ?? false,
				info.Rewards,
				_assetManager);
            _resultUI.SetCoinPurseTotal(info.ActivityResultType is ActivityResultType.PlayerVictory ? info.CoinsObtained : info.LostCoins);
            _resultUI.SetHealthValue(info.TotalLife, info.RoomStartingLife);
			_resultUI.OnContinue = () =>
			{
				onContinue();
			};
		}

		private void ShowFinalResult(CombatRoomResult info, Action onContinue)
		{
			_resultUINewEquipment.HidePopUp();
			base.ShowResult(info, onContinue);
		}

		public void SetEquip(CombatRoomResult info, Action onContinue)
		{
			ShowFinalResult(info, onContinue);
			equip.IsEquip = true;
		}
		public void DiscardEquip(CombatRoomResult info, Action onContinue)
		{
			ShowFinalResult(info, onContinue);
			equip.IsEquip = false;
		}
	}
}