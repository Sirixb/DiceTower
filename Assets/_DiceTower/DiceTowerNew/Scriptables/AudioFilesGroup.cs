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
        [SerializeField] public List<AudioInfo> _audioFiles;
    }

#if UNITY_EDITOR
    //[UnityEditor.CustomEditor(typeof(AudioFilesGroup))]
    public class AudioFilesGroupEditor : UnityEditor.Editor
    {
        private AudioFilesGroup _target;

        private void OnEnable()
        {
            _target = target as AudioFilesGroup;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button("Reset last"))
            {
                UnityEditor.Undo.RecordObject(_target, "AudioGroupA");
                UnityEditor.EditorUtility.SetDirty(_target);

                if(_target._audioFiles.Count > 0)
                {
                    _target._audioFiles[_target._audioFiles.Count - 1] = new AudioInfo();
                }
            }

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
