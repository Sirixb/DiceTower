using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class PlayerStatsUI : LifeStatUI
    {
        [SerializeField] private TextMeshProUGUI _coinsText;

        public void SetCoinsValue(string text, int value)
        {
            _coinsText.text = $"{text} <sprite={Consts.IDs.CoinAssetBundleID}>{value}";
        }
    }
}