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
        weaponName.text = data.EquipValue.ToString();
        var icon = gameAssetsManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, data.GetEquipmentIconName());
        iconContainer.sprite = icon;
        for (int i = 0; i < diceVisuals.Count; i++)
        {
            diceVisuals[i].SetValue(data.Dices[i].DieValue.ToString());
            diceVisuals[i].SetBackground(diceBackgrounds[(int)data.Effect]);
            diceVisuals[i].SetBackgroundColor(data.Effect);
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
