using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RouletteElement : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private Image image;

    public void Set(PrizeData prizeData)
    {
        image.sprite = prizeData.icon;
        this.title.text = prizeData.title;
    }
}