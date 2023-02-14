using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class HealthBarUI : MonoBehaviour
    {
        public Image image;

        public void SetFillAmount(float fillAmount)
        {
            image.fillAmount = fillAmount;
        }
    }
}