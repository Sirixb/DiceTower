using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class EquipmentUI : MonoBehaviour
    {
        [SerializeField] protected Image _icon;
        [SerializeField] protected TMP_Text _levelText;

        public virtual void SetInfo(Sprite icon, string level)
        {
            _icon.sprite = icon;
            _levelText.text = level;
        }
    }
}
