using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class DiceCard : CardBase
    {
        [SerializeField] private TMP_Text diceValue;
        private int diceIndex;
        private int diceResult;
        [SerializeField] private Image cardColor;
        [SerializeField] private UIButton animator;
        public event Action<int> OnDiceSelected;
        public DiceResponse diceResponse;
        
        public void Set(int diceIndex, DiceResponse diceResponse, Color color)
        {
            this.diceResponse = diceResponse;
            this.diceIndex = diceIndex;
            this.diceResult = diceResponse.diceResult;
            diceValue.text = diceResult.ToString();
            diceValue.color = color;
        }

        public void ShowSelected(bool isSelected)
        {
            cardColor.color = isSelected ? Color.green : Color.white;
        }


        public void SelectCard()
        {
            OnDiceSelected?.Invoke(diceIndex);
        }

        public IEnumerator ShowAnimation()
        {
            animator.SetState(UISelectionState.Highlighted);
            yield return new WaitForSeconds(1);
            animator.SetState(UISelectionState.Normal);
        }
    }
}