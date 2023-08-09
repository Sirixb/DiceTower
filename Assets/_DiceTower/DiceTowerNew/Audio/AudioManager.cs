using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.Audio;

namespace DiceTowerNew
{
    public class AudioManager
    {
        private static Dictionary<string, AudioFilesGroup> _audioGroups;
        private static Dictionary<string, List<AudioSource>> _audioSourcesPool;

        private static Transform _sfxAudioSourceParent;
        private static Transform _musicAudioSourceParent;
        private static Transform _voAudioSourceParent;

        private static MonoBehaviour _mono;
        public static float _musicTransitionSpeed = 3f;
        private static AudioInfo _prevAudioInfo;

        private static Dictionary<AudioInfo, float> _audioTime;
        private static Coroutine _musicCoroutine;

        public AudioManager(MonoBehaviour master, GameAssetsManager assetManager, Transform parent)
        {
            _mono = master;

            _audioSourcesPool = new Dictionary<string, List<AudioSource>>()
            {
                { Consts.IDs.Audio.SfxCode, new List<AudioSource>() },
                { Consts.IDs.Audio.VoCode, new List<AudioSource>() },
                { Consts.IDs.Audio.UICode, new List<AudioSource>() },
                { Consts.IDs.Audio.MusicCode, new List<AudioSource>() },
            };

            _audioGroups = new Dictionary<string, AudioFilesGroup>()
            {
                { Consts.IDs.Audio.SfxCode, assetManager.LoadContainer<AudioFilesGroup>(Consts.IDs.Audio.Container.SFXContainer) },
                { Consts.IDs.Audio.VoCode, assetManager.LoadContainer<AudioFilesGroup>(Consts.IDs.Audio.Container.VOContainer) },
                { Consts.IDs.Audio.UICode, assetManager.LoadContainer<AudioFilesGroup>(Consts.IDs.Audio.Container.UIContainer) },
                { Consts.IDs.Audio.MusicCode, assetManager.LoadContainer<AudioFilesGroup>(Consts.IDs.Audio.Container.MusicContainer) }
            };

            _audioTime = new Dictionary<AudioInfo, float>();

            var audioObjParent = new GameObject("Audio");
            audioObjParent.transform.parent = parent;

            _sfxAudioSourceParent = new GameObject("SFX").transform;
            _sfxAudioSourceParent.parent = audioObjParent.transform;

            _musicAudioSourceParent = new GameObject("Music").transform;
            _musicAudioSourceParent.parent = audioObjParent.transform;

            _voAudioSourceParent = new GameObject("VO").transform;
            _voAudioSourceParent.parent = audioObjParent.transform;
        }

        public static void PlayRandomSound(string[] sounds)
        {
            var sound = sounds[UnityEngine.Random.Range(0, sounds.Length)];

            PlaySound(sound);
        }

        public void SetDefault()
        {
            Master master = _mono as Master;
            ApplyAudioValue(PlayerPrefs.GetFloat(master.musicPref, .5f));
            ApplyVfxValue(PlayerPrefs.GetFloat(master.vfxPref, .5f));
        }

        public void ApplyAudioValue(float value)
        {
            Master master = _mono as Master;
            PlayerPrefs.SetFloat(master.musicPref, value);
            value = 20 * Mathf.Log10(value);
            master.audioMixer.SetFloat(master.musicPref, Mathf.Lerp(-80, 60, value));
        }

        public void ApplyVfxValue(float value)
        {
            Master master = _mono as Master;
            PlayerPrefs.SetFloat(master.vfxPref, value);
            value = 20 * Mathf.Log10(value);
            master.audioMixer.SetFloat(master.vfxPref, Mathf.Lerp(-80, 60, value));
        }

        private static string ParseGroupCode(string id)
        {
            var groupCode = default(string);

            if (id.StartsWith(Consts.IDs.Audio.SfxCode))
            {
                groupCode = Consts.IDs.Audio.SfxCode;
            }
            else if (id.StartsWith(Consts.IDs.Audio.VoCode))
            {
                groupCode = Consts.IDs.Audio.VoCode;

            }
            else if (id.StartsWith(Consts.IDs.Audio.UICode))
            {
                groupCode = Consts.IDs.Audio.UICode;
            }
            else if (id.StartsWith(Consts.IDs.Audio.MusicCode))
            {
                groupCode = Consts.IDs.Audio.MusicCode;
            }

            return groupCode;
        }

        public static void PlaySound(string id)
        {
            var groupCode = ParseGroupCode(id);

            if (_audioGroups != null && _audioGroups.TryGetValue(groupCode, out var audioGroup))
            {
                var audioSource = GetFreeAudioSource(groupCode);

                if (audioSource != null)
                {
                    var audioInfo = audioGroup.GetAudioInfo(id);

                    SetAudioData(audioSource, audioInfo);

                    audioSource.PlayOneShot(audioInfo.Clip);

                    Debug.Log($"Sound: '{id}', group: {groupCode}");
                }
            }
            else
            {
                Debug.LogError($"Group code {groupCode} not implemented yet!");
            }
        }

        private static void SetAudioData(AudioSource audioSource, AudioInfo audioInfo)
        {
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
        }


        public static void StopMusic()
        {
            // TODO:
        }

        public void Update()
        {

        }

        public static void PlayMusic(string id, bool startFromBegining = false)
        {
            var groupCode = ParseGroupCode(id);

            if (_audioGroups.TryGetValue(groupCode, out var audioGroup))
            {
                var audioSource = GetFreeAudioSource(groupCode);

                if (audioSource != null)
                {
                    var audioInfo = audioGroup.GetAudioInfo(id);
                    SetAudioData(audioSource, audioInfo);

                    if(_musicCoroutine != null)
                    {
                        _mono.StopCoroutine(_musicCoroutine);
                    }

                    _musicCoroutine = _mono.StartCoroutine(TransitionToMusic(audioSource, audioInfo, startFromBegining));

                    //audioSource.Stop();
                    SetAudioData(audioSource, audioInfo);

                    //audioSource.clip = audioInfo.Clip;
                    //audioSource.Play();

                    Debug.Log($"Sound: '{id}', group: {groupCode}");
                }
            }
            else
            {
                Debug.LogError($"Group code {groupCode} not implemented yet!");
            }
        }

        private static IEnumerator TransitionToMusic(AudioSource source, AudioInfo info, bool startFromBegining)
        {
            if (info != _prevAudioInfo)
            {
                while (source.volume > 0.001f)
                {
                    source.volume -= Time.deltaTime * _musicTransitionSpeed;

                    yield return null;
                }

                if (_prevAudioInfo != null)
                {
                    if (_audioTime.ContainsKey(_prevAudioInfo))
                    {
                        _audioTime[_prevAudioInfo] = source.time;
                    }
                }

                _prevAudioInfo = info;

                source.volume = 0;

                source.Stop();
                source.clip = info.Clip;

                var time = 0f;

                if (_audioTime.ContainsKey(info))
                {
                    if (startFromBegining)
                    {
                        _audioTime[info] = 0;
                    }
                    else
                    {
                        time = _audioTime[info];
                    }
                }
                else
                {
                    _audioTime.Add(info, 0);
                }


                source.time = time;

                source.Play();

                while (source.volume < 0.9f)
                {
                    source.volume += Time.deltaTime * _musicTransitionSpeed;
                    yield return null;
                }

                source.volume = 1;
            }
        }

        /// <summary>Removes all the sfx audio sources (ideal after exiting a tower).</summary>
        /// <param name="group"></param>
        public static void ClearSFXGroup()
        {
            DestroyGroup(_sfxAudioSourceParent);
        }

        private static void DestroyGroup(Transform group)
        {
            while (group.childCount > 0)
            {
                GameObject.Destroy(group.GetChild(0).gameObject);
            }
        }

        private static AudioSource GetFreeAudioSource(string groupCode)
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

        private static AudioSource InstanceAudioSource(string groupCode, List<AudioSource> audioSources)
        {
            if (audioSources.Count < Consts.IDs.Audio.MaxAudioSourcesPerGroup)
            {
                var audioSource = new GameObject(groupCode + "_" + audioSources.Count).AddComponent<AudioSource>();

                if (groupCode.Equals(Consts.IDs.Audio.SfxCode) || groupCode.Equals(Consts.IDs.Audio.UICode))
                {
                    audioSource.transform.parent = _sfxAudioSourceParent.transform;
                    audioSources.Add(audioSource);
                }
                else if (groupCode.Equals(Consts.IDs.Audio.VoCode))
                {
                    audioSource.transform.parent = _voAudioSourceParent.transform;
                    audioSources.Add(audioSource);
                }
                else if (groupCode.Equals(Consts.IDs.Audio.MusicCode))
                {
                    if (audioSources.Count >= 1)
                    {
                        GameObject.Destroy(audioSource.gameObject);

                        return audioSources[0];
                    }
                    else
                    {
                        audioSources.Add(audioSource);
                        audioSource.transform.parent = _musicAudioSourceParent;
                    }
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