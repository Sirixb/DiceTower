using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsController : MonoBehaviour
{
    public string audioPref, vfxPref;
    public AudioMixer audioMixer;
    public Slider musicSlider, vfxSlider;

    // Start is called before the first frame update
    void Start()
    {
        ApplyAudioValue(PlayerPrefs.GetFloat(audioPref, 0));
        musicSlider.value = PlayerPrefs.GetFloat(audioPref, 0);
        ApplyVfxValue(PlayerPrefs.GetFloat(vfxPref, 0));
        vfxSlider.value = PlayerPrefs.GetFloat(vfxPref, 0);
    }

    public void ApplyAudioValue(float value)
    {
        PlayerPrefs.SetFloat(audioPref, value);
        audioMixer.SetFloat(audioPref, Mathf.Lerp(-80,6,value));
    }

    public void ApplyVfxValue(float value)
    {
        PlayerPrefs.SetFloat(vfxPref, value);
        audioMixer.SetFloat(vfxPref, Mathf.Lerp(-80, 6, value));
    }
}
