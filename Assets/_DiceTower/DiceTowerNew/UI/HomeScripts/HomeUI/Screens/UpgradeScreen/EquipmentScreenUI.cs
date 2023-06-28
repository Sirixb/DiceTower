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
        [SerializeField] private CategorySideBarUI _categorySidebar;

        private GameAssetsManager _assetManager;
        private ClientMsgSender _sender;

        //private List<UpgradeItemUI> _instancedItems;
        [SerializeField] private UpgradeItemUI[] _itemsUI;
        private Dictionary<EquipmentType, Equipment[]> _equipments;

        public void Init(ClientMsgSender sender, GameAssetsManager assetManager)
        {
            _sender = sender;
            _assetManager = assetManager;

            //if (_instancedItems == null)
            //{
            //    _instancedItems = new List<UpgradeItemUI>();
            //}
            _equipments = new Dictionary<EquipmentType, Equipment[]>();
            _categorySidebar.Init(OnCategorySelected);
        }

        public void ShowUnlockedEquipments(Dictionary<EquipmentType, int> totalEquipment, Equipment[] equipments, Action<EquipmentType, AbstractEnum> onUnlockCallback)
        {
            // Test

           // var dices = new Die[]
           // {
           //     new Die() { DieValue = 2 },
           //     new Die() { DieValue = 1 },
           //     new Die() { DieValue = 4 },
           //     new Die() { DieValue = 0 },
           //     new Die() { DieValue = 5 },
           //     new Die() { DieValue = 5 },
           // };

           // var dices2 = new Die[]
           //{
           //     new Die() { DieValue = -5 },
           //     new Die() { DieValue = 4 },
           //     new Die() { DieValue = 11 },
           //     new Die() { DieValue = 0 },
           //     new Die() { DieValue = 6 },
           //     new Die() { DieValue = 9 },
           //};

           // var dices3 = new Die[]
           //{
           //     new Die() { DieValue = 12 },
           //     new Die() { DieValue = 8 },
           //     new Die() { DieValue = 1 },
           //     new Die() { DieValue = 7 },
           //     new Die() { DieValue = 4 },
           //     new Die() { DieValue = 1 },
           //};
           // equipments = new Equipment[]
           // {
           //     new Equipment() { EquipmentType = EquipmentType.Gloves, EquipValue = GlovesEquipment.BigEnd, Level = 1, Dices = dices },
           //     new Equipment() { EquipmentType = EquipmentType.Belt, EquipValue = BeltEquipment.MiddleComfort, Level = 1, Dices = dices2 },
           //     new Equipment() { EquipmentType = EquipmentType.Armor, EquipValue = ArmorEquipment.LowerNumbers, Level = 1, Dices = dices3 },
           //     new Equipment() { EquipmentType = EquipmentType.Armor, EquipValue = ArmorEquipment.StrangeOdds, Level = 1, Dices = dices2 },
           // };

            _popup.OnReqUpgrade = onUnlockCallback;

            var defaultEquipmentCount = Enum.GetNames(typeof(EquipmentType)).Length;
            
            _equipments.Clear();

            for (int i = 0; i < defaultEquipmentCount; i++)
            {
                var type = (EquipmentType)i;

                var equipmentsSelected = equipments.Where(x => x.EquipmentType == type);

                if (equipmentsSelected.Count() > 0)
                {
                    _equipments.Add(type, equipmentsSelected.ToArray());
                }
                else
                {
                    _equipments.Add(type, new Equipment[0]);
                }
            }

            // choose the first category by default
            _categorySidebar.OpenCategory(EquipmentType.Sword);
        }

        private void OnCategorySelected(EquipmentType type)
        {
            Debug.Log(type);

            PopulateItems(type, _equipments[type]);
        }
        private void PopulateItems(EquipmentType type, IEnumerable<Equipment> equipments)
        {
            var equipmentCount = equipments.Count();

            for (int i = 0; i < _itemsUI.Length; i++)
            {
                var upgradeUiItem = _itemsUI[i];

                if (equipmentCount > i)
                {
                    var index = i;

                    var equipment = equipments.ElementAt(index);

                    var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, Utils.GetEquipmentIconName(type, equipment.EquipValue));

                    upgradeUiItem.SetInfo(icon, equipment.Level, true);
                    upgradeUiItem.SetUpgradeIconEnable(equipment.Level < Consts.MaxEquipmentUpgradeLevel);

                    upgradeUiItem.OnClick = () =>
                    {
                        _sender.ReqEquipmentUpgradeCost(equipment.EquipmentType, equipment.EquipValue, (msg) =>
                        {
                            Debug.Log("Show popup");
                            _popup.Show(icon, equipment, msg.Cost, msg.PlayerCoins);
                        });
                    };
                }
                else
                {
                    var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, $"{type}_Locked");

                    upgradeUiItem.SetInfo(icon, 0, false);
                }

                //_instancedItems.Add(upgradeUiItem);
            }
        }

        //public void ShowUnlockedEquipments(Dictionary<EquipmentType, int> totalEquipment, Equipment[] equipments, Action<EquipmentType, AbstractEnum> onUnlockCallback)
        //{
        //    Clear();

        //    _equipment = equipments;
        //    _popup.OnReqUpgrade = onUnlockCallback;

        //    // TODO: the count should be dependant of the equipment type

        //    var defaultEquipmentCount = Enum.GetNames(typeof(EquipmentType)).Length;
        //    var countREMOVE = totalEquipment.Sum(x => x.Value) - defaultEquipmentCount;

        //    for (int i = 0; i < countREMOVE; i++)
        //    {
        //        var upgradeUiItem = default(UpgradeItemUI);

        //        if (equipments.Length > i)
        //        {
        //            upgradeUiItem = Instantiate(_upgradeitemUIprefab, _equipmentParent);// _upgradeitemsUIInstanced[i];

        //            var index = i;

        //            var equipment = equipments[i];

        //            var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, Utils.GetEquipmentIconName(equipment.EquipmentType, equipment.EquipValue));

        //            upgradeUiItem.SetInfo(icon, equipments[i].Level, true);
        //            upgradeUiItem.SetUpgradeIconEnable(equipments[i].Level < Consts.MaxEquipmentUpgradeLevel);

        //            upgradeUiItem.OnClick = () =>
        //            {
        //                var equipment = _equipment[index];

        //                _sender.ReqEquipmentUpgradeCost(equipment.EquipmentType, equipment.EquipValue, (msg) =>
        //                {
        //                    Debug.Log("Show popup");
        //                    _popup.Show(icon, equipment, msg.Cost, msg.PlayerCoins);
        //                });
        //            };
        //        }
        //        else
        //        {
        //            var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, "Locked");

        //            upgradeUiItem = Instantiate(_upgradeitemUIprefab, _equipmentParent);

        //            upgradeUiItem.SetInfo(icon, 0, false);
        //        }

        //        _instancedItems.Add(upgradeUiItem);
        //    }
        //}

        //public void Clear()
        //{
        //    if (_instancedItems.Count > 0)
        //    {
        //        for (int i = 0; i < _instancedItems.Count; i++)
        //        {
        //            Destroy(_instancedItems[i].gameObject);
        //        }

        //        _instancedItems.Clear();
        //    }
        //}
    }
}
