using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class EquipmentScreenUI : MonoBehaviour
    {
        [SerializeField] private UpgradeItemUI _upgradeitemUIprefab;

        [SerializeField] private RectTransform _equipmentParent;

        [SerializeField] private TextMeshProUGUI _screenTitleText;
        [SerializeField] private EquipmentUpgradePopupUI _popup;

        private List<Equipment> _equipment;

        private GameAssetsManager _assetManager;

        private List<UpgradeItemUI> _upgradeitemsUIInstanced;


        public void Init(GameAssetsManager assetManager)
        {
            _assetManager = assetManager;

            if(_upgradeitemsUIInstanced == null)
            {
                _upgradeitemsUIInstanced = new List<UpgradeItemUI>();
            }
        }

        public void ShowUnlockedEquipments(List<Equipment> equipments, Action<EquipmentType, AbstractEnum> onUnlockCallback)
        {
            Clear();

            _equipment = equipments;
            _popup.OnReqUpgrade = onUnlockCallback;

            for (int i = 0; i < 6/*equipments.Count*/; i++)
            {
                var upgradeUiItem = Instantiate(_upgradeitemUIprefab, _equipmentParent);// _upgradeitemsUIInstanced[i];

                var index = i;

                var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.UpgradeIconsContainer, equipments[i].EquipmentType.ToString());

                upgradeUiItem.SetInfo(icon, equipments[i].Level.ToString());

                upgradeUiItem.OnClick = () =>
                {
                    // show popup with this equipment info
                    var equipment = _equipment[index];

                    Debug.Log("Show popup");
                    _popup.Show(icon, equipment);
                };

                _upgradeitemsUIInstanced.Add(upgradeUiItem);
            }
        }

        public void Clear()
        {
            if (_upgradeitemsUIInstanced.Count > 0)
            {
                for (int i = 0; i < _upgradeitemsUIInstanced.Count; i++)
                {
                    Destroy(_upgradeitemsUIInstanced[i].gameObject);
                }

                _upgradeitemsUIInstanced.Clear();
            }
        }
    }
}
