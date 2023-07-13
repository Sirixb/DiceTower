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

    public void SetBackgroundColor(Effect effect)
    {
        switch (effect)
        {
            case Effect.None:
                    diceBackground.color = Color.white;
                break;
            case Effect.Poison:
                    diceBackground.color = new Color( 0, 0, 0, 1);
                break;
            case Effect.Electricity:
                    diceBackground.color = Color.yellow;
                break;
            case Effect.Curse:
                    diceBackground.color = new Color(0, 0, 0, 1);
                break;
            case Effect.Ice:
                    diceBackground.color = new Color(0, 0, 0, 1);
                break;
            case Effect.Fire:
                    diceBackground.color = Color.red;
                break;
            default:
                    diceBackground.color = Color.white;
                break;
        }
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
