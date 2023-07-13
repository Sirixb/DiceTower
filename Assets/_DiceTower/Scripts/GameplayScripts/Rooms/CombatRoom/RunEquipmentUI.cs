using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DiceTower;
using DiceTowerNew;

public class RunEquipmentUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI elementalDamageText;
    [SerializeField] TextMeshProUGUI weaponName;
    [SerializeField] TextMeshProUGUI bonusText;
    [SerializeField] Image iconContainer;
    [SerializeField] TextMeshProUGUI levelIcon;
    [SerializeField] List<DiceVisual> diceVisuals = new List<DiceVisual>();
    [SerializeField] List<Sprite> diceBackgrounds = new List<Sprite>();

    [SerializeField] List<Sprite> elementalIcons = new List<Sprite>();
    [SerializeField] Image elementalIcon;

    public void ShowCurrentEquipment(DiceTowerNew.Equipment data, GameAssetsManager gameAssetsManager)
    {
        if (data.Effect != Effect.None)
        {
            elementalDamageText.text = $"+{data.ElementMultiplier} {data.Effect} \n damage";
        }
        else
        {
            elementalDamageText.text = "None";
        }
        
        weaponName.text = data.EquipValue.Name;
        if (data.EquipValue.Name.Contains("Default"))
        {
            weaponName.text = "Basic " + data.EquipmentType.ToString();
        }
        var icon = gameAssetsManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, data.GetEquipmentIconName());
        iconContainer.sprite = icon;
        levelIcon.text = data.Level.ToString();
        for (int i = 0; i < diceVisuals.Count; i++)
        {
            diceVisuals[i].SetValue(data.Dices[i].DieValue.ToString());
            diceVisuals[i].SetBackground(diceBackgrounds[(int)data.Effect]);

            Color targetColor;
            switch (data.Effect)
            {
                case Effect.None:
                    targetColor = Color.white;
                    break;
                case Effect.Poison:
                    targetColor = new Color(0.0627451f, 0.4784314f, 0.07843138f, 1);
                    break;
                case Effect.Electricity:
                    targetColor = new Color(1, 0.9058824f, 0.02745098f, 1);
                    break;
                case Effect.Curse:
                    targetColor = new Color(0.2588235f, 0.0627451f, 0.4784314f, 1);
                    break;
                case Effect.Ice:
                    targetColor = new Color(0.4078432f, 0.4078432f, 0.4784314f, 1);
                    break;
                case Effect.Fire:
                    targetColor = new Color(0.4784314f, 0.0627451f, 0.0627451f, 1);
                    break;
                default:
                    targetColor = Color.white;
                    break;
            }

            elementalDamageText.color = targetColor;
            elementalIcon.color = targetColor;

            if (data.Effect == Effect.None)
            {
                elementalIcon.color = new Color(0, 0, 0, 0);
            }

            if (data.Effect == Effect.Electricity || data.Effect == Effect.None)
            {
                elementalDamageText.color = Color.black;
            }

            diceVisuals[i].SetBackgroundColor(data.Effect,targetColor);
            elementalIcon.sprite = elementalIcons[(int)data.Effect];
        }
    }

    //None,
    //Poison,
    //Electricity,
    //Curse,
    //Ice,
    //Fire
}
