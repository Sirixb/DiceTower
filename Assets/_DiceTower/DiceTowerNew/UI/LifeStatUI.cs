using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public class LifeStatUI : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI _lifeText;
        [SerializeField] protected Image _progressBarImage;
        private int? _initialLife;

        public void SetLifeValue(int value, int? initialLife = null)
        {
            // If the value is negative, make a clamp to zero
            if (value < 0)
                value = 0;

            if (!_initialLife.HasValue && initialLife.HasValue)
                _initialLife = value;

            if (_progressBarImage is not null)
                _progressBarImage.DOFillAmount(value is not 0 && (_initialLife ?? value) is not 0 ? (float)value / (float)(_initialLife ?? value) : 0, 0.25f);

            _lifeText.text = $"{value} / {_initialLife ?? value}";
        }
    }
}