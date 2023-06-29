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
                    OpenCategory((EquipmentType)index);
                });
            }
        }

        public void OpenCategory(EquipmentType type)
        {
            _categoryName.text = type.ToString();
            _onCategorySelected?.Invoke(type);
        }
    }
}
