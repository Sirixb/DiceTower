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
        
        [SerializeField] private TMP_Text _healthText;
        [SerializeField] private TMP_Text _goldText;

        private int _totalHealth;
        private int _maxHealth;

        public void SetValues(int maxHealth)
        {
            _totalHealth = maxHealth;
            _maxHealth = maxHealth;
            SetHealthText(_totalHealth);
        }

        public void SetPlayerDamageReceived(int damage)
        {
            _totalHealth -= damage;
            if (_totalHealth <= 0)
            {
                Debug.Log($"Player Dead");
            }
            else
            {
                playerHealthBar.SetFillAmount((float)_totalHealth / _maxHealth);
                SetHealthText(_totalHealth);
            }
        }

        private void SetHealthText(int currentHealth)
        {
            _healthText.text = $"{currentHealth}";
        }

        public void SetBossHealth(int health, int maxHealth)
        {
            bossHealthBar.SetFillAmount((float)health / maxHealth);
        }

        public void SetCharacterGold(int value)
        {
            _goldText.text = value.ToString();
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