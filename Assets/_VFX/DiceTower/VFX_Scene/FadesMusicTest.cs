using DiceTowerNew;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadesMusicTest : MonoBehaviour
{
    [SerializeField] private float musicTransitionSpeed;

    private void Start()
    {
        musicTransitionSpeed = AudioManager._musicTransitionSpeed;
    }
    void Update()
    {
         AudioManager._musicTransitionSpeed = musicTransitionSpeed;
    }
}
