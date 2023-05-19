using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class EquipScreenManager : HomeScreenControllerBase
    {
        [SerializeField] private SpriteContainer _icons;

        private ClientMsgSender _netSender;
        private GameAssetsManager _assetManager;

        [SerializeField] private Image _testIcon;

        [SerializeField] private EquipmentScreenUI _equipmentScreenUI;


        public override void OnInit(ClientMsgSender sender, GameAssetsManager assetManager)
        {
            _netSender = sender;
            _assetManager = assetManager;
            _equipmentScreenUI.Init(assetManager);
        }

        public override void OnScreenEnter()
        {
            //_testIcon.sprite = _assetManager.LoadSprite(Consts.IDs.Sprite.UpgradeIconsContainer, "Test");

            _netSender.ReqUnlockedEquipments(S2C_ReqUnlockedEquipments);
        }

        private void S2C_ReqUnlockedEquipments(S2C_ReqUnlockedEquipments msg)
        {
            _equipmentScreenUI.ShowUnlockedEquipments(msg.Equipment, OnUpgradeItem);
        }

        public void OnUpgradeItem(EquipmentType type, AbstractEnum value)
        {
            _netSender.ReqUpgradeEquipment(type, value, (msg) =>
            {
                Debug.Log("upgrade : " + type);
                _netSender.ReqUnlockedEquipments(S2C_ReqUnlockedEquipments);

                // Event showing
            });
        }


        public override void OnScreenExit()
        {
        }
    }

}
