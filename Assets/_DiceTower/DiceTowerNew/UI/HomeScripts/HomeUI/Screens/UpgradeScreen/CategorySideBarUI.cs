using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class CategorySideBarUI : MonoBehaviour
    {
        [SerializeField] private Button[] _categoryButton;

        [SerializeField] private TextMeshProUGUI _categoryName;

        [SerializeField] private Sprite BgBtnsDefault;

        [SerializeField] private Sprite BgBtnsHighligh;

        private Button currentButtonSelected = null;

        private Action<EquipmentType> _onCategorySelected;
        /*
        Sword,
        Helmet,
        Armor,
        Gloves,
        Belt,
        Boots*/

        public void Init(Action<EquipmentType> onCategorySelected)
        {
            _onCategorySelected = onCategorySelected;

            for (int i = 0; i < _categoryButton.Length; i++)
            {
                var onclick = _categoryButton[i].onClick;
                onclick.RemoveAllListeners();

                var index = i;

                onclick.AddListener(() =>
                {
                    SelectButtonWithIndex((int)index);
                    OpenCategory((EquipmentType)index);
                });
            }
        }

        public void OpenCategory(EquipmentType type)
        {
            _categoryName.text = type.ToString();
            _onCategorySelected?.Invoke(type);

            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_Upgrade_UpgradeTab);
        }

        public void SetInteractableBtns(bool isInteractable)
        {
            Array.ForEach(_categoryButton, objBtn => objBtn.interactable = isInteractable);
        }

        public void SelectButtonWithIndex(int btnIndex)
        {
            if (currentButtonSelected)
            {
                RectTransform auxRectTransform = currentButtonSelected.gameObject.GetComponent<RectTransform>();
                auxRectTransform.localScale = new Vector3(1f, 1f, 1f);

                currentButtonSelected.image.sprite = BgBtnsDefault;
            }

            currentButtonSelected = _categoryButton[btnIndex];

            RectTransform auxRectT = currentButtonSelected.gameObject.GetComponent<RectTransform>();
            auxRectT.localScale = new Vector3(1.1f, 1.1f, 1.1f);

            currentButtonSelected.image.sprite = BgBtnsHighligh;
        }

        public void SelectDefaultCategory()
        {
            _categoryButton[0].onClick.Invoke();
        }
    }
}
