using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    [CreateAssetMenu]
    public class VFXPrefabGroup : ScriptableObject
    {
        [SerializeField] private List<VFXInfo> _vfxList;
        private Dictionary<string, VFXInfo> _VfxPrefabsDict;

        private void OnEnable()
        {
            if (Application.isPlaying)
            {
                Init();
            }
        }

        private void Init()
        {
            _VfxPrefabsDict = new Dictionary<string, VFXInfo>();

            for (int i = 0; i < _vfxList.Count; i++)
            {
                var file = _vfxList[i];

                _VfxPrefabsDict.Add(file.Name, file);
            }
        }

        public VFXControl GetVFX(string vfxName)
        {
            if (_VfxPrefabsDict == null)
            {
                Init();
            }

            if (_VfxPrefabsDict.TryGetValue(vfxName, out VFXInfo vfx))
            {
                return vfx.VFXControl;
            }

            Debug.LogError($"Cannot find vfx '{vfxName}' in the '{name}' scriptableObject group.");

            return null;
        }

        private void OnValidate()
        {
            if(_vfxList == null)
            {
                _vfxList = new List<VFXInfo>();
            }
        }
    }

#if UNITY_EDITOR
    [UnityEditor.CustomEditor(typeof(VFXPrefabGroup))]
    public class VFXPRefabGroupEditor : UnityEditor.Editor
    {
        private VFXPrefabGroup _target;

        private List<VFXInfo> _vfxList;

        private void OnEnable()
        {
            _target = target as VFXPrefabGroup;

            _vfxList = (List<VFXInfo>)_target.GetType().GetField("_vfxList", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(_target);
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            GUI.enabled = _vfxList != null;
            if (GUILayout.Button("Copy consts names to clipboad"))
            {
                var str = new StringBuilder();

                for (int i = 0; i < _vfxList.Count; i++)
                {
                    var name = _vfxList[i].Name;

                    var nameClean = name;// name.Substring(index+1, name.Length - index-1);

                    str.AppendLine($"public const string {nameClean} = \"{name}\";");
                }

                UnityEditor.EditorGUIUtility.systemCopyBuffer = str.ToString();
            }
        }
    }
#endif

    [Serializable]
    public class VFXInfo
    {
        public string Name;
        public VFXControl VFXControl;
    }
}
