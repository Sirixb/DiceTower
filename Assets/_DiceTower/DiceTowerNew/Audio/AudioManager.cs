using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class AudioManager
    {
        private Dictionary<string, AudioFilesGroup> _audioGroups;

        private Dictionary<string, List<AudioSource>> _audioSourcesPool;


        private Transform _sfxAudioSourceParent;
        private Transform _voAudioSourceParent;

        public AudioManager(GameAssetsManager assetManager, Transform parent)
        {
            _audioSourcesPool = new Dictionary<string, List<AudioSource>>()
            {
                { Consts.IDs.Audio.SfxCode, new List<AudioSource>() },
                { Consts.IDs.Audio.VoCode, new List<AudioSource>() },
            };

            _audioGroups = new Dictionary<string, AudioFilesGroup>()
            {
                { Consts.IDs.Audio.SfxCode, assetManager.LoadContainer<AudioFilesGroup>(Consts.IDs.Audio.Container.SFXContainer) },
                { Consts.IDs.Audio.VoCode, assetManager.LoadContainer<AudioFilesGroup>(Consts.IDs.Audio.Container.VOContainer) }
            };


            var audioObjParent = new GameObject("Audio");
            audioObjParent.transform.parent = parent;


            _sfxAudioSourceParent = new GameObject("SFX").transform;
            _sfxAudioSourceParent.parent = audioObjParent.transform;


            _voAudioSourceParent = new GameObject("VO").transform;
            _voAudioSourceParent.parent = audioObjParent.transform;
        }

        public void PlaySound(string soundClip)
        {
            var groupCode = soundClip.Substring(0, 3);

            if (_audioGroups.TryGetValue(groupCode, out var audioGroup))
            {
                var audioSource = GetFreeAudioSource(groupCode);

                if (audioSource != null)
                {
                    var audioInfo = audioGroup.GetAudioInfo(soundClip);

                    audioSource.outputAudioMixerGroup = audioInfo.Output;
                    audioSource.mute = audioInfo.Mute;
                    audioSource.bypassEffects = audioInfo.ByPassEffects;
                    audioSource.bypassListenerEffects = audioInfo.ByPassListenerEffects;
                    audioSource.bypassReverbZones = audioInfo.ByPassReverbZones;
                    audioSource.playOnAwake = audioInfo.PlayOnAwake;
                    audioSource.loop = audioInfo.Loop;
                    audioSource.priority = audioInfo.Priority;
                    audioSource.volume = audioInfo.Volume;
                    audioSource.pitch = audioInfo.Pitch;
                    audioSource.panStereo = audioInfo.StereoPan;
                    audioSource.reverbZoneMix = audioInfo.ReverbZoneMix;

                    audioSource.PlayOneShot(audioInfo.Clip);

                    Debug.Log($"Sound: '{soundClip}', group: {groupCode}");
                }
            }
            else
            {
                Debug.LogError($"Group code {groupCode} not implemented yet!");
            }
        }

        private AudioSource GetFreeAudioSource(string groupCode)
        {
            var audioSources = _audioSourcesPool[groupCode];
            var audioSourceOut = default(AudioSource);

            if (audioSources.Count == 0)
            {
                audioSourceOut = InstanceAudioSource(groupCode, audioSources);
            }

            for (int i = 0; i < audioSources.Count; i++)
            {
                var audioSource = audioSources[i];

                if (!audioSource.isPlaying)
                {
                    audioSourceOut = audioSource;
                }
            }

            if (audioSourceOut == null)
            {
                audioSourceOut = InstanceAudioSource(groupCode, audioSources);
            }

            return audioSourceOut;
        }

        private AudioSource InstanceAudioSource(string groupCode, List<AudioSource> audioSources)
        {
            if (audioSources.Count < Consts.IDs.Audio.MaxAudioSourcesPerGroup)
            {
                var audioSource = new GameObject(groupCode + "_" + audioSources.Count).AddComponent<AudioSource>();
                audioSources.Add(audioSource);

                if (groupCode.Equals("SFX"))
                {
                    audioSource.transform.parent = _sfxAudioSourceParent.transform;
                }
                else if (groupCode.Equals("VO"))
                {
                    audioSource.transform.parent = _voAudioSourceParent.transform;
                }
                else
                {
                    Debug.LogError($"Group code {groupCode} not implemented yet!");
                }

                return audioSource;
            }
            else
            {
                Debug.Log($"Max audio sources for group code '{groupCode}' reached!");
            }

            return null;
        }
    }
}
