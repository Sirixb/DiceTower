using DiceTowerNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace DiceTowerEditor
{
    public class DiceTowerDataEditor : EditorWindow
    {
        private GUIStyle _buttonStyle;

        public static void OnOpen()
        {
            var window = GetWindow<DiceTowerDataEditor>();
            window.Show();
            window.titleContent = new GUIContent("Equipment Editor");
        }

        private Rect _sidebarRect = new Rect(0, 22, 230, 0);
        private Rect _clientRect = new Rect(230, 22, 500, 0);

        private void OnEnable()
        {
        }

        Die[] dieFace = new Die[6]
        {
            new Die() { DieValue = 1 },
            new Die() { DieValue = 2 },
            new Die() { DieValue = 3 },
            new Die() { DieValue = 4 },
            new Die() { DieValue = 5 },
            new Die() { DieValue = 6 },
        };

        private Effect _Effect_test;
        private Texture2D _texture;

        private void OnGUI()
        {
            _sidebarRect.height = Screen.height - 44;

            _clientRect.height = Screen.height;
            _clientRect.width = EditorGUIUtility.currentViewWidth - _clientRect.x; 
            
            if (_buttonStyle == null)
            {
                _buttonStyle = new GUIStyle(GUI.skin.button);
                _buttonStyle.alignment = TextAnchor.MiddleLeft;
                _buttonStyle.padding.left = 10;

                _names = Enum.GetNames(typeof(EquipmentType));

            }
            _selected = GUILayout.Toolbar(_selected, _names);

            SideBar();

            GUILayout.BeginArea(_clientRect);

            GUILayout.BeginVertical(EditorStyles.helpBox);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Icon", GUILayout.MaxWidth(100));
            _texture = (Texture2D)EditorGUILayout.ObjectField(_texture, typeof(Texture2D), false, GUILayout.Width(70), GUILayout.Height(70));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Effect", GUILayout.MaxWidth(100));
            _Effect_test = (Effect)EditorGUILayout.EnumPopup(_Effect_test);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Equip Name", GUILayout.MaxWidth(100));
            var name = GUILayout.TextField($"Name");
            GUILayout.EndHorizontal();

            int index = 0;
            GUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label($"Die faces ({dieFace.Sum(x => x.DieValue)})");

           
            
            for (int j = 0; j < dieFace.Length / 3; j++)
            {
                GUILayout.BeginHorizontal();
                for (int i = 0; i < dieFace.Length / 2; i++)
                {
                    var value = EditorGUILayout.IntField(dieFace[index].DieValue);

                    dieFace[index].DieValue = value;

                    index++;
                }
                GUILayout.EndHorizontal();
            }


            GUILayout.EndVertical();

            GUILayout.EndVertical();

            GUILayout.EndArea();
        }

        private EquipmentType _equipmentType;
        private int _selected;
        private string[] _names;

        private Vector2 _scroll;

        private void SideBar()
        {

            GUILayout.BeginArea(_sidebarRect, EditorStyles.helpBox);

            GUILayout.BeginHorizontal();
            GUILayout.TextField("");
            if (GUILayout.Button("New", GUILayout.MaxWidth(36)))
            {

            }
            GUILayout.EndHorizontal();

            _scroll = GUILayout.BeginScrollView(_scroll);

            var equipmentType = (EquipmentType)_selected;
            var enumType = Utils.GetEquipmentEnum(equipmentType);

            var names = Enum.GetNames(enumType.GetType());

            for (int i = 0; i < names.Length; i++)
            {
                GUILayout.BeginHorizontal();

                Utils.GetEquipmentValue(equipmentType, i);

                if (GUILayout.Button(SplitCamelCase(names[i]), _buttonStyle, GUILayout.Height(30)))
                {
                    _equipmentType = (EquipmentType)i;
                }

                if (GUILayout.Button("X", _buttonStyle, GUILayout.Width(30), GUILayout.Height(30)))
                {
                    _equipmentType = (EquipmentType)i;
                }


                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();

        }

        public static string SplitCamelCase(string input)
        {
            return System.Text.RegularExpressions.Regex.Replace(input, "([A-Z])", " $1", System.Text.RegularExpressions.RegexOptions.Compiled).Trim();
        }

        public string GetEnumTemplate(string enumName, params string[] elements)
        {
            var str = new StringBuilder();
            
            str.AppendLine("// CAUTION: Please don't modify, these values are generated by a tool!");
            str.AppendLine("namespace DiceTowerNew\n{");
            str.AppendLine($@"   public enum {enumName}");
            str.AppendLine(@"   {");

            for (int i = 0; i < elements.Length; i++)
            {
                str.AppendLine($@"      {elements[i]},");
            }
            str.AppendLine(@"   }");
            str.AppendLine("}");

            return str.ToString();
        }

        /*namespace DiceTowerNew
{
    public enum SwordEquipment
    {
        Default,
        MasterSword,
    }
}
*/
    }
}
