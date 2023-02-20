using Doozy.Runtime.UIManager.Components;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames.TilesAndTraps {
    public class TileUI : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private Image selected;
        [SerializeField] private Image background;
        public UIButton Button;

        /// <summary> Sets the result of the TrapUIButton </summary>
        /// <param name="sprite">The Sprite to be set</param>
        public void SetResult(Sprite sprite) {
            image.gameObject.SetActive(sprite != null);
            image.sprite = sprite;
        }

        /// <summary> Set the color of the TrapUIButton <summary>
        public void SetColor(Color color) => background.color = color;

        /// <summary> Cleans the TrapUIButton <summary>
        public void Clean() => image.gameObject.SetActive(false);
    }
}