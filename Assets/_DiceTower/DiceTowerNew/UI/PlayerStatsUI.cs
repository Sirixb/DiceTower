using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class PlayerStatsUI : LifeStatUI
    {
        [SerializeField] private TextMeshProUGUI _coinsText;

        public void SetCoinsValue(string text, int? value = null)
        {
            _coinsText.text = $"{text}{(value.HasValue ? $" <sprite={Consts.IDs.CoinAssetBundleID}>{value}" : string.Empty)}";
        }
    }
}