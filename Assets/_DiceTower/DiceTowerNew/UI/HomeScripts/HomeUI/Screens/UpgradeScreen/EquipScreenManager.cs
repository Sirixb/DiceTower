using DiceTowerNew.Analytics;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class EquipScreenManager : HomeScreenControllerBase
    {
        private ClientMsgSender _netSender;

        [SerializeField] private EquipmentScreenUI _equipmentScreenUI;
        [SerializeField] private PersistentTopUIManager _topUIManager;


        public override void OnInit(ClientMsgSender sender, GameAssetsManager assetManager)
        {
            _netSender = sender;
            _equipmentScreenUI.Init(sender, assetManager);
        }

        public override void OnScreenEnter()
        {
            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_UpgradeMenu);
            Debug.Log("Upgrade menu");
            _netSender.ReqUnlockedEquipments(S2C_ReqUnlockedEquipments);
        }

        private void S2C_ReqUnlockedEquipments(S2C_ReqUnlockedEquipments msg)
        {
            _equipmentScreenUI.ShowUnlockedEquipments(msg.AllEquipmentCount, msg.UnlockedEquipment, OnUpgradeItem);
        }

        public void OnUpgradeItem(EquipmentType type, AbstractEnum value, int currentEquipmentLevel, Equipment equipment)
        {
            _netSender.ReqUpgradeEquipment(type, value, (msg) =>
            {
                Debug.Log("upgrade : " + type);

                _netSender.ReqPlayerRunData(req =>
                {
                    // Because, for the moment, the only currency used by upgrade is coins, we can assume that the first currency is the one we want
                    var auxQuantity = msg.Cost.Currencies[0].Item2;
                    var auxStartKeyBalance = req.RunData.TotalCoins;

                    // Send the analytics
                    PlayfabAnalytics._instance.UpdateCommodity(
                        CommodityID.Coin,
                        TransactionType.Buy,
                        auxQuantity,
                        ($"{type.ToString()}_{value.Name}", "equipment_upgrade"),
                        endBalance: auxStartKeyBalance);

                    // Send the analytics
                    PlayfabAnalytics._instance.SendPlayerEventUnified("item_upgrade", new Dictionary<string, object>()
                    {
                        { "commodity_id", value.Name },
                        { "commodity_type", type.ToString() },
                        { "coins_spent", auxQuantity },
                        { "start_level", currentEquipmentLevel },
                        { "end_level", equipment.Level }
                    });
                });

                _netSender.ReqUnlockedEquipments(S2C_ReqUnlockedEquipments);
                _topUIManager.GetCurrency();
                // Event showing
            });
        }


        public override void OnScreenExit()
        {
            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_DailyMenu);
        }
    }

}
