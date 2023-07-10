using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KeysCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Text;
    [SerializeField] private string restOfText;

    private void OnEnable()
    {
        Text.text = PlayerPrefs.GetInt("Keys", 0) + restOfText;
    }
}
