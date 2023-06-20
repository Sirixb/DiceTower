using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Analytics;

namespace DiceTowerNew
{
    public class EquipmentScreenUI : MonoBehaviour
    {
        [SerializeField] private UpgradeItemUI _upgradeitemUIprefab;

        [SerializeField] private RectTransform _equipmentParent;

        [SerializeField] private TextMeshProUGUI _screenTitleText;
        [SerializeField] private EquipmentUpgradePopupUI _popup;

        private Equipment[] _equipment;

        private GameAssetsManager _assetManager;
        private ClientMsgSender _sender;

        private List<UpgradeItemUI> _instancedItems;

        public void Init(ClientMsgSender sender, GameAssetsManager assetManager)
        {
            _sender = sender;
            _assetManager = assetManager;

            if (_instancedItems == null)
            {
                _instancedItems = new List<UpgradeItemUI>();
            }
        }

        public void ShowUnlockedEquipments(Dictionary<EquipmentType, int> totalEquipment, Equipment[] equipments, Action<EquipmentType, AbstractEnum> onUnlockCallback)
        {
            Clear();

            _equipment = equipments;
            _popup.OnReqUpgrade = onUnlockCallback;

            // TODO: the count should be dependant of the equipment type

            var defaultEquipmentCount = Enum.GetNames(typeof(EquipmentType)).Length;
            var countREMOVE = totalEquipment.Sum(x => x.Value) - defaultEquipmentCount;

            for (int i = 0; i < countREMOVE; i++)
            {
                var upgradeUiItem = default(UpgradeItemUI);

                if (equipments.Length > i)
                {
                    upgradeUiItem = Instantiate(_upgradeitemUIprefab, _equipmentParent);// _upgradeitemsUIInstanced[i];

                    var index = i;

                    var equipment = equipments[i];

                    var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.UpgradeIconsContainer, Utils.GetEquipmentIconName(equipment.EquipmentType, equipment.EquipValue));

                    upgradeUiItem.SetInfo(icon, equipments[i].Level, true);
                    upgradeUiItem.SetUpgradeIconEnable(equipments[i].Level < Consts.MaxEquipmentUpgradeLevel);

                    upgradeUiItem.OnClick = () =>
                    {
                        var equipment = _equipment[index];

                        _sender.ReqEquipmentUpgradeCost(equipment.EquipmentType, equipment.EquipValue, (msg) =>
                        {
                            Debug.Log("Show popup");
                            _popup.Show(icon, equipment, msg.Cost, msg.PlayerCoins);
                        });
                    };
                }
                else
                {
                    var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.UpgradeIconsContainer, "Locked");

                    upgradeUiItem = Instantiate(_upgradeitemUIprefab, _equipmentParent);

                    upgradeUiItem.SetInfo(icon, 0, false);
                }

                _instancedItems.Add(upgradeUiItem);
            }
        }

        public void Clear()
        {
            if (_instancedItems.Count > 0)
            {
                for (int i = 0; i < _instancedItems.Count; i++)
                {
                    Destroy(_instancedItems[i].gameObject);
                }

                _instancedItems.Clear();
            }
        }
    }
}
