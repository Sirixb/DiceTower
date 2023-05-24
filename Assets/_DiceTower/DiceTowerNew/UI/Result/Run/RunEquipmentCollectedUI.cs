using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RunEquipmentCollectedUI : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _levelText;

        public void SetItemInfo(RewardUIInfo data)
        {
            var equip = data.Info as EquipmentReward;

            _image.sprite = data.Sprite;
            _nameText.text = equip.Name;
            _levelText.text = equip.Level.ToString();
        }
    }
}
