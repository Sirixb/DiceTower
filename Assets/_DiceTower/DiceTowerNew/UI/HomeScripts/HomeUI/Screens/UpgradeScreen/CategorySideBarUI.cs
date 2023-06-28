using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class CategorySideBarUI : MonoBehaviour
    {
        [SerializeField] private Button[] _categoryButton;


        /*
        Sword,
        Helmet,
        Armor,
        Gloves,
        Belt,
        Boots*/

        public void Init(Action<EquipmentType> onCategorySelected)
        {
            for (int i = 0; i < _categoryButton.Length; i++)
            {
                var onclick = _categoryButton[i].onClick;
                onclick.RemoveAllListeners();

                var index = i;

                onclick.AddListener(() =>
                {
                    onCategorySelected?.Invoke((EquipmentType)index);
                });
            }
        }
    }
}
