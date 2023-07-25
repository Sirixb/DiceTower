using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DiceTowerNew;

public class DiceVisual : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI valueText;
    [SerializeField] Image diceBackground;
    
    public void SetValue(string diceValue)
    {
        valueText.text = diceValue;
    }

    public void SetBackground(Sprite sprite)
    {
        diceBackground.sprite = sprite;
    }

    public void SetBackgroundColor(Effect effect, Color targetColor)
    {
        diceBackground.color = targetColor;
        if (effect == Effect.None)
        {
            valueText.color = Color.black;
        }
        else
        {
            valueText.color = Color.white;
        }
    }
}
