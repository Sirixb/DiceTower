using System.Collections;
using System.Collections.Generic;
using Doozy.Runtime.UIManager.Components;
using UnityEngine;
using UnityEngine.UI;

public class TrapUIButton : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Image selected;
    [SerializeField] private Image background;

    public void SetResult(Sprite sprite)
    {
        image.gameObject.SetActive(sprite != null);
        image.sprite = sprite;
    }

    public void Select()
    {
    }

    public void Clean()
    {
        image.gameObject.SetActive(false);
    }

    public void SetColor(Color color)
    {
        background.color = color;
    }
}