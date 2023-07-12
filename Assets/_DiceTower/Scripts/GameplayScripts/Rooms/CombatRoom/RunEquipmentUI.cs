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

    public void ShowCurrentEquipment(DiceTowerNew.Equipment data, GameAssetsManager gameAssetsManager)
    {
        elementalDamageText.text = data.ElementMultiplier.ToString();
        weaponName.text = data.EquipValue.ToString();
        var icon = gameAssetsManager.LoadSprite(Consts.IDs.Sprite.RewardIconsContainer, data.GetEquipmentIconName());
        iconContainer.sprite = icon;
    }
}
