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
    void Awake()
    {
        ApplyAudioValue(PlayerPrefs.GetFloat(audioPref, .5f));
        musicSlider.value = PlayerPrefs.GetFloat(audioPref, .5f);
        ApplyVfxValue(PlayerPrefs.GetFloat(vfxPref, .5f));
        vfxSlider.value = PlayerPrefs.GetFloat(vfxPref, .5f);
    }

    public void ApplyAudioValue(float value)
    {
        PlayerPrefs.SetFloat(audioPref, value);
        value = 20 * Mathf.Log10(value);
        audioMixer.SetFloat(audioPref, Mathf.Lerp(-80,60,value));
    }

    public void ApplyVfxValue(float value)
    {
        PlayerPrefs.SetFloat(vfxPref, value);
        value = 20 * Mathf.Log10(value);
        audioMixer.SetFloat(vfxPref, Mathf.Lerp(-80, 60, value));
    }
}
