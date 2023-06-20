using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Audio;

namespace DiceTowerNew
{
    [CreateAssetMenu]
    public class AudioFilesGroup : ScriptableObject
    {
        [SerializeField] List<AudioInfo> _audioFiles;
    }

    [Serializable]
    public class AudioInfo
    { 
        public string Name;
        public AudioClip Clip;
        public AudioMixerGroup Output;
        public bool Mute;
        public bool ByPassEffects;
        public bool ByPassListenerEffects;
        public bool ByPassReverbZones;
        public bool PlayOnAwake;
        public bool Loop;

        [Range(0, 256)] public int Priority;
        [Range(0f, 1.0f)] public float Volume;
        [Range(0f, 3.0f)] public float Pitch;
        [Range(0f, 1.0f)] public float StereoPan;
        [Range(0f, 1.1f)] public float ReverbZoneMix;
    }
}
