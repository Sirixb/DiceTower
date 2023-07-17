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

        public void OnUpgradeItem(EquipmentType type, AbstractEnum value)
        {
            _netSender.ReqUpgradeEquipment(type, value, (msg) =>
            {
                Debug.Log("upgrade : " + type);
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
