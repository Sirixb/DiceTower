using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Platforms;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(PlatformMask))]
public class PlatformMaskDrawer : PropertyDrawer {
    static string[] options = Enum.GetNames(typeof(Platform));

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
        property.FindPropertyRelative("value").intValue = EditorGUI.MaskField(position, "Platforms", property.FindPropertyRelative("value").intValue, options);
    }
}
