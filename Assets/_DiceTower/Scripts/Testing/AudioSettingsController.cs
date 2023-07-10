using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioSettingsController : MonoBehaviour
{
    public string audioPref, vfxPref;
    public AudioMixer audioMixer;

    // Start is called before the first frame update
    void Start()
    {
        ApplyAudioValue(PlayerPrefs.GetFloat(audioPref, 0));
        ApplyVfxValue(PlayerPrefs.GetFloat(vfxPref, 0));
    }

    public void ApplyAudioValue(float value)
    {
        PlayerPrefs.SetFloat(audioPref, value);
        audioMixer.SetFloat(audioPref, value);
    }

    public void ApplyVfxValue(float value)
    {
        PlayerPrefs.SetFloat(vfxPref, value);
        audioMixer.SetFloat(vfxPref, value);
    }
}
