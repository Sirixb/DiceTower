using DiceTower.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public class TopUIView : MonoBehaviour {
        public Image firstContainerImage;
        public TMP_Text viewNameText, firstContainerText, coinsText;

        public void UpdateTopUI(string _viewName, (bool _isUsingCurrency, int _quantity, CurrencyType? _currencyType) _firstContainer, int _coinsQuantity) {
            viewNameText.text = _viewName;
            firstContainerText.text = _firstContainer._quantity.ToString();
            coinsText.text = _coinsQuantity.ToString();

            if (_firstContainer._currencyType.HasValue) { 
                //TODO: change the sprite according its currency type into a texture database
            }
        }
    }
}
