using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Timba.UI {
    public class SpritePreview : MonoBehaviour, IPreview {
        public TextMeshProUGUI displayText;
        public Image[] images;

        public void UpdatePreview(IPreviewable previewable) {
            if(displayText != null) {
                displayText.text = previewable.DisplayName;
            }
            for(int i = 0; i < images.Length; i++) {
                images[i].sprite = previewable.Sprites[i];
                images[i].preserveAspect = true;
            }
        }
    }
}