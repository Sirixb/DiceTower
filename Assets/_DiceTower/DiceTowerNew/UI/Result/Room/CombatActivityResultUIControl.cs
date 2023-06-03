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

        public Sprite sprite;
        Equipment equipment;
        EquipmentReward equipmentReward;
        private ClientMsgSender _sender;
        private GameAssetsManager _assetManager;

        private EquipmentReward equip;

        Sprite iconNewEquipment, iconCurrentEquipment;
        public void Init(ClientMsgSender sender, GameAssetsManager assetManager)
        {
            _sender = sender;
            _assetManager = assetManager;
        }

        protected override void ShowResult(CombatRoomResult info, Action onContinue)
        {
            // test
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

                                var spriteContainer = Consts.IDs.Sprite.UpgradeIconsContainer;

                                var currentEquipmentType = responseEquipment.CurrentEquipment.EquipmentType.ToString();
                                var currentEquipmentName = responseEquipment.CurrentEquipment.EquipValue.Name.ToString();
                                // var iconCurrentEquipment = _assetManager.LoadSprite(spriteContainer, currentEquipmentType + "_" + currentEquipmentName);


                                var rewardEquipmentType = responseEquipment.EquipmentReward.Type.ToString();
                                var rewardEquipmentName = responseEquipment.EquipmentReward.Value.Name.ToString();
                                // var iconNewEquipment = _assetManager.LoadSprite(spriteContainer, rewardEquipmentType + "_" + rewardEquipmentName);

                                var playerCurrentEquipment = responseEquipment.CurrentPlayerEquipment;


                                for (int i = 0; i < playerCurrentEquipment.Count; i++)
                                {
                                    var equipmentType = playerCurrentEquipment[i].EquipmentType.ToString();
                                    var equipmentName = playerCurrentEquipment[i].EquipValue.Name.ToString();
                                    // _resultUINewEquipment._Icons[i].sprite = _assetManager.LoadSprite(spriteContainer, equipmentType + "_" + equipmentName);

                                    var buttonIndex = i;
                                    var buttonEquipmentType = equipmentType;
                                    var buttonEquipmentName = equipmentName;

                                    _resultUINewEquipment._equipmentButtons[i].onClickEvent.AddListener(() =>
                                     {
                                         Debug.Log(":::::: presiono:::::::::");
                                         Debug.Log("Presionó el botón: " + buttonIndex);
                                         Debug.Log("Tipo de equipo: " + buttonEquipmentType);
                                         Debug.Log("Nombre del equipo: " + buttonEquipmentName);
                                         _resultUINewEquipment._toolTip.SetActive(true);
                                     });
                                }

                                /* _resultUI.OnContinue = () => */
                                _resultUINewEquipment.ShowPopUp(iconNewEquipment, responseEquipment.EquipmentReward, iconCurrentEquipment, responseEquipment.CurrentEquipment/*,  playerCurrentEquipment */);
                            });
                }
            }
            _resultUINewEquipment.OnEquip = () => SetEquip(info, onContinue); ;
            _resultUINewEquipment.OnDiscard = () => DiscardEquip(info, onContinue);


            // TODO: rewards
            //info.Rewards
            var isPlayerWin = info.ActivityResultType == ActivityResultType.PlayerVictory;
            _resultUI.SetWin(isPlayerWin);
            _resultUI.SetBetCoins(info.Bet.GetBet);
            _resultUI.SetCoinResult(isPlayerWin ? info.CoinsObtained : info.LostCoins);
            _resultUI.SetCoinPurseTotal(info.TotalCoins);
            _resultUI.SetHealthValue(info.TotalLife, info.RoomStartingLife);
            _resultUI.OnContinue = () =>
            {
                //HideResults();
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