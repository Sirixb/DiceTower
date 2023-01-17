using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Timba.UI {
    [RequireComponent(typeof(Button))]
    public class SelectButton : MonoBehaviour {
        public Button Button => GetComponent<Button>();

        [Tooltip("Optional TextMeshPro text to show the selectable display name")]
        public TextMeshProUGUI displayNameText;
        [Tooltip("Optional Image to show the selectable icon")]
        public Image iconImage;

        private ISelectable _selectable;
        public ISelectable Selectable {
            get { return _selectable; }
            set {
                _selectable = value;
                if(displayNameText != null) {
                    displayNameText.text = _selectable.DisplayName;
                }
                if(iconImage != null) {
                    iconImage.sprite = _selectable.Icon;
                }
            }
        }
    } 
}