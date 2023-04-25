using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class BetCard : CardBase
    {
        [SerializeField] private GameObject coinImage;

        public void SetCoinImage(bool state)
        {
            coinImage.SetActive(state);
        }

    }
}