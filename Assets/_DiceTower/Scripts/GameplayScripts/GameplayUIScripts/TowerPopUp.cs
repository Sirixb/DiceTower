using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerPopUp : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI title, keys; 
    // Remove This Class Later
    [SerializeField] string nameText,keysText;

    public void Change()
    {
        title.text = nameText;
        keys.text = PlayerPrefs.GetInt("Keys", 0) + keysText;
    }
}
