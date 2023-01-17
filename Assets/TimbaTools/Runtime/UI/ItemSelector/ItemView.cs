using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace Timba.Inventories
{
    /// <summary>
    /// Visual representation of an item in an inventory
    /// </summary>
    public class ItemView : MonoBehaviour
    {
        public bool isSelected;
        public TextMeshProUGUI itemNameText;
        public Sprite icon;

        [ShowInInspector]
        private Item m_item;
        public Item Item
        {
            get => m_item;
            set
            {
                m_item = value;
                if (m_item != null)
                {
                    itemNameText.text = m_item.definition.displayName;
                    icon = m_item.definition.icon;
                }
                else
                {
                    Debug.LogErrorFormat("ItemView {0} is being assigned a null Item", this);
                }
            }
        }
    }
}