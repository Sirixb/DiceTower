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
        //value = 2 * Mathf.Log10(value);
        audioMixer.SetFloat(audioPref, Mathf.Log10(value) * 20);
    }

    public void ApplyVfxValue(float value)
    {
        PlayerPrefs.SetFloat(vfxPref, value);
        //value = 2 * Mathf.Log10(value);
        audioMixer.SetFloat(vfxPref, Mathf.Log10(value) * 20);
    }
}
