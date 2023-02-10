using System;
using Doozy.Runtime.UIManager.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class CombatUI : MonoBehaviour
    {
        public event Action OnRollDiceButton;

        private EnemyCard[] _enemyCards;
        [SerializeField] private UIButton uiButton;

        [SerializeField] private HealthBarUI playerHealthBar;
        [SerializeField] private HealthBarUI bossHealthBar;
        [SerializeField] private TMP_Text healthValue;

        public void SetCharacterHealth(int health, int maxHealth)
        {
            playerHealthBar.SetFillAmount((float)health / maxHealth);
        }

        public void SetBossHealth(int health, int maxHealth)
        {
            bossHealthBar.SetFillAmount((float)health / maxHealth);
        }

        public void SetCharacterGold(int value)
        {
            healthValue.text = value.ToString();
        }

        public void RollDices()
        {
            OnRollDiceButton?.Invoke();
        }

        public void ActiveRollDices(bool b)
        {
            uiButton.interactable = b;
        }

        public void SetUI(bool isBossRoom)
        {
            playerHealthBar.gameObject.SetActive(isBossRoom);
            bossHealthBar.gameObject.SetActive(isBossRoom);
        }
    }
}