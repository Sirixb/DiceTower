using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class TowerUI : MonoBehaviour
    {
        public Action OnClick { get; set; }
        [SerializeField] private TextMeshProUGUI _levelText;
        public int NecesaryKeys;

        public void Init(TowerBasicInfo info)
        {
            if(info != null)
            {
                _levelText.text = $"Level {info.Level.ToString()}";
            }
        }

        public void _OnClicked()
        {
            OnClick?.Invoke();
        }
    }
}
