using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace DiceTowerNew
{
    [CreateAssetMenu]
    public class AudioFilesGroup : ScriptableObject
    {
        [SerializeField] private List<AudioInfo> _audioFiles;
        private Dictionary<string, AudioInfo> _audioFilesDict;

        private void OnEnable()
        {
            if (Application.isPlaying)
            {
                Init();
            }
        }

        private void Init()
        {
            _audioFilesDict = new Dictionary<string, AudioInfo>();

            for (int i = 0; i < _audioFiles.Count; i++)
            {
                var file = _audioFiles[i];

                _audioFilesDict.Add(file.Name, file);
            }
        }

        public AudioInfo GetAudioInfo(string soundClip)
        {
            if(_audioFilesDict == null)
            {
                Init();
            }

            if (_audioFilesDict.TryGetValue(soundClip, out AudioInfo audioInfo))
            {
                return audioInfo;
            }

            Debug.LogError($"Cannot find audio '{soundClip}' in the '{name}' scriptableObject group.");

            return null;
        }
    }

#if UNITY_EDITOR
    [UnityEditor.CustomEditor(typeof(AudioFilesGroup))]
    public class AudioFilesGroupEditor : UnityEditor.Editor
    {
        private AudioFilesGroup _target;

        private List<AudioInfo> _audioFiles;

        private void OnEnable()
        {
            _target = target as AudioFilesGroup;

            _audioFiles = (List<AudioInfo>)_target.GetType().GetField("_audioFiles", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(_target);
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button("Copy consts names to clipboad"))
            {
                var str = new StringBuilder();

                for (int i = 0; i < _audioFiles.Count; i++)
                {
                    var name = _audioFiles[i].Name;

                    //var index = 0;
                    //for (int j = name.Length-1; j > 0; j--)
                    //{
                    //    if (name[j] == '_')
                    //    {
                    //        index = j;
                    //        break;
                    //    }
                    //}

                    var nameClean = name;// name.Substring(index+1, name.Length - index-1);

                    str.AppendLine($"public const string {nameClean} = \"{name}\";");
                }

                EditorGUIUtility.systemCopyBuffer = str.ToString();
            }

            //if (GUILayout.Button("Reset last"))
            //{
            //    UnityEditor.Undo.RecordObject(_target, "AudioGroupA");
            //    UnityEditor.EditorUtility.SetDirty(_target);

            //    if (_audioFiles.Count > 0)
            //    {
            //        _audioFiles[_audioFiles.Count - 1] = new AudioInfo();
            //    }
            //}
        }
    }
#endif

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

        [SerializeField][Range(0, 256)] public int Priority = 128;
        [SerializeField][Range(0f, 1.0f)] public float Volume = 1;
        [SerializeField][Range(0f, 3.0f)] public float Pitch = 1;
        [SerializeField][Range(0f, 1.0f)] public float StereoPan;
        [SerializeField][Range(0f, 1.1f)] public float ReverbZoneMix = 1;
    }
}
