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

        [SerializeField] private UpgradeItemUI[] _upgradeitemsUI;
        [SerializeField] private TextMeshProUGUI _screenTitleText;
        [SerializeField] private EquipmentUpgradePopupUI _popup;

        private List<Equipment> _equipment;

        public Action<EquipmentType, AbstractEnum> OnReqUpgrade;
        private GameAssetsManager _assetManager;

        public void Init(GameAssetsManager assetManager)
        {
            _assetManager = assetManager;
        }

        public void ShowUnlockedEquipments(List<Equipment> equipment, Action<EquipmentType, AbstractEnum> onUnlockCallback)
        {
            _equipment = equipment;

            for (int i = 0; i < _upgradeitemsUI.Length; i++)
            {
                var containsEquipment = equipment.Count > i;

                var upgradeUiItem = _upgradeitemsUI[i];

                var index = i;

                if (containsEquipment)
                {
                    var icon = _assetManager.LoadSprite(Consts.IDs.Sprite.UpgradeIconsContainer, equipment[i].EquipmentType.ToString());

                    upgradeUiItem.SetInfo(icon, equipment[i].Level.ToString());

                    upgradeUiItem.OnClick = () =>
                    {
                        // show popup with this equipment info
                        var equipment = _equipment[index];

                        Debug.Log("Show popup");
                        _popup.Show(icon, equipment);
                    };
                }

                upgradeUiItem.gameObject.SetActive(containsEquipment);
            }
        }

        public void Clear()
        {

        }
    }
}
