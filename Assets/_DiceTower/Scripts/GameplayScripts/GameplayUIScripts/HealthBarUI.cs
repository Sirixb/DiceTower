using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class HealthBarUI : MonoBehaviour
    {
        public Image image;
        /// <summary>
        /// Set the fill amount of the health bar
        /// </summary>
        /// <param name="fillAmount">The new fill amount of the health bar</param>
        public void SetFillAmount(float fillAmount)
        {
            image.fillAmount = fillAmount;
        }
    }
}