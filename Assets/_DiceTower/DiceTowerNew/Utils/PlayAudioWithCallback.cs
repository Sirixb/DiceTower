using DiceTowerNew;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayAudioWithCallback : MonoBehaviour
{
    [SerializeField] string audioName;
    
    public void PlayAudio()
    {
        AudioManager.PlaySound(audioName);
    }
}
