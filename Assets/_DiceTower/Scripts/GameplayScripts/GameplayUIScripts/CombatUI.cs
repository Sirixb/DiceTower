using System;
using Doozy.Runtime.UIManager.Components;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class CombatUI : MonoBehaviour
    {
        public event Action OnRollDiceButton;

        private EnemyCard[] _enemyCards;
        [SerializeField] private UIButton uiButton;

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