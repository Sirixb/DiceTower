using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class PlayerStatsUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _coinsText;
        [SerializeField] private TextMeshProUGUI _lifeText;


        public void SetCoinsValue(int value)
        {
            _coinsText.text = value.ToString();
        }

        public void SetLifeValue(int value)
        {
            _lifeText.text = value.ToString();
        }
    }
}