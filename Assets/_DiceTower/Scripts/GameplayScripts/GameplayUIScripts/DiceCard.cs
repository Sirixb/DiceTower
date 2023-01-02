using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DiceCard : MonoBehaviour
{
    [SerializeField] private TMP_Text diceValue;
    private int diceIndex;
    private int diceResult;

    public void Set(int diceIndex, int diceResult)
    {
        this.diceIndex = diceIndex;
        this.diceResult = diceResult;
        diceValue.text = diceResult.ToString();
    }
}