using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DiceTowerNew;
using Language.Lua;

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

    public void SetTextColor(Effect effect)
    {
        //diceBackground.color = targetColor;

        switch (effect)
        {
            case Effect.None:
                ConvertColorHex("#B1D9E3", "#000000");
                break;
            case Effect.Electricity:
                ConvertColorHex("#FFE707", "#5E5500");
                break;
            case Effect.Curse:
                ConvertColorHex("#42107A", "#100021");
                break;
            case Effect.Fire:
                ConvertColorHex("#7A1010", "#1C0000");
                break;
            case Effect.Poison:
                ConvertColorHex("#107A14", "#002401");
                break;
            case Effect.Ice:
                ConvertColorHex("#10687A", "#001E24");
                break;

            default:
                break;
        }
    }

    private void ConvertColorHex(string targetColorHexDice, string targetColorHexText)
    {
        Color targetColor;
        if (ColorUtility.TryParseHtmlString(targetColorHexDice, out targetColor))
        {
            //_propertyBlock.SetColor("_BaseColor", targetColor);
            //dieMeshRenderer.SetPropertyBlock(_propertyBlock);
        }
        else
        {
            Debug.LogError("Invalid color hexadecimal code " + targetColorHexDice);
        }

        Color targetColorText;
        if (ColorUtility.TryParseHtmlString(targetColorHexText, out targetColorText))
        {
            valueText.color = targetColorText;
        }
        else
        {
            Debug.LogError("Invalid color hexadecimal code " + targetColorHexText);
        }
    }
}
