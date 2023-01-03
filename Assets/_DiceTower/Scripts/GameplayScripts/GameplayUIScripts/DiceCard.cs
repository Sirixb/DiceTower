using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DiceCard : MonoBehaviour
{
    [SerializeField] private TMP_Text diceValue;
    private int diceIndex;
    private int diceResult;
    [SerializeField] private Image cardColor;
    public event Action<int> OnDiceSelected;

    public void Set(int diceIndex, int diceResult)
    {
        this.diceIndex = diceIndex;
        this.diceResult = diceResult;
        diceValue.text = diceResult.ToString();
    }

    public void ShowSelected(bool isSelected)
    {
        cardColor.color = isSelected ? Color.green : Color.white;
    }


    public void SelectCard()
    {
        OnDiceSelected?.Invoke(diceIndex);
    }
}