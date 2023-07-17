using DiceTowerNew;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppearMusic : MonoBehaviour
{
    [SerializeField] string audioToPlay;
    private void OnEnable()
    {
        AudioManager.PlaySound(audioToPlay);
    }
}
