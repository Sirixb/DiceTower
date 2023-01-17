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

        [SerializeField] private Image healthBar;
        [SerializeField] private TMP_Text healthValue;

        public void SetCharacterHealth(int health, int maxHealth)
        {
            healthBar.fillAmount = (float)health / maxHealth;
            healthValue.text = health.ToString();
        }

        public void RollDices()
        {
            OnRollDiceButton?.Invoke();
        }

        public void ActiveRollDices(bool b)
        {
            uiButton.interactable = b;
        }
    }
}