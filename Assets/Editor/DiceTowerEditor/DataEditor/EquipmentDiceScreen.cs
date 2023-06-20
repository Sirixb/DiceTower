using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using DiceTowerNew;

namespace DiceTowerEditor
{
    public class EquipmentDiceScreen : IScreenEditor
    {
        public string Name => "Equipment Dice";

        private Rect _sidebarRect = new Rect(0, 22, 230, 0);
        private Rect _clientRect = new Rect(230, 22, 500, 0);
        public string EnumPath => Application.dataPath + "/_DiceTower/DiceTowerNew/Model/Data/Enums";
        public string JsonsPath => Application.dataPath + "/_DiceTower/DiceTowerNew/Jsons";
        public string EquipmentJsonPath => JsonsPath + "/Equipments.txt";
        private bool _startedToCompile = false;
        private GUIStyle _buttonStyle;

        private Dictionary<EquipmentType, List<Equipment>> _equipments;

        private string _newEnumName;
        private EquipmentType _equipmentType;
        private int _selected;
        private string[] _names;
        private bool _aboutToCompile;

        private Vector2 _scroll;
        private Equipment _currentEquipment;
        private SpriteContainer _iconAsset;

        public void OnEnable()
        {
            var exist = File.Exists(EquipmentJsonPath);
            string json = null;

            if (exist)
            {
                json = File.ReadAllText(EquipmentJsonPath);
            }

            if (!string.IsNullOrEmpty(json))
            {
                _equipments = JsonConvert.DeserializeObject<Dictionary<EquipmentType, List<Equipment>>>(json);

                foreach (var item in _equipments)
                {
                    var valueType = Utils.GetEquipmentEnum(item.Key);
                    var values = Enum.GetValues(valueType.GetType());

                    for (int i = 0; i < item.Value.Count; i++)
                    {
                        var value = (Enum)values.GetValue(i);
                        item.Value[i].EquipValue = value;
                    }
                }

                Save();
            }
            else
            {
                InitEquipmentData();
            }
        }

        private void UpdateEnum(string enumName, List<string> contents)
        {
            var value = contents.ToList();

            if (!value.Contains("Default"))
            {
                value.Insert(0, "Default");
            }

            var template = GetEnumTemplate(enumName, value.ToArray());
            File.WriteAllText(EnumPath + $"/{enumName}.cs", template);

            AssetDatabase.Refresh();
        }


        private void Init()
        {
            if (_buttonStyle == null)
            {
                _buttonStyle = new GUIStyle(GUI.skin.button);
                _buttonStyle.alignment = TextAnchor.MiddleLeft;
                _buttonStyle.padding.left = 10;

                _names = Enum.GetNames(typeof(EquipmentType));

                _iconAsset = AssetDatabase.LoadAssetAtPath<SpriteContainer>("Assets/_DiceTower/DiceTowerNew/Scriptables/UpgradeIcons.asset");

                if (_iconAsset == null)
                {
                    _iconAsset = ScriptableObject.CreateInstance<SpriteContainer>();

                    AssetDatabase.CreateAsset(_iconAsset, "Assets/_DiceTower/DiceTowerNew/Scriptables/UpgradeIcons.asset");
                    AssetDatabase.Refresh();
                }
            }
        }

        private void InitEquipmentData()
        {
            if (_equipments == null)
            {
                _equipments = new Dictionary<EquipmentType, List<Equipment>>();
            }
            else
            {
                _equipments.Clear();
            }

            for (int i = 0; i < _names.Length; i++)
            {
                var type = (EquipmentType)i;


                var valueType = Utils.GetEquipmentEnum(type);
                var values = Enum.GetValues(valueType.GetType());

                var list = new List<Equipment>();

                for (int j = 0; j < values.Length; j++)
                {
                    var value = (Enum)values.GetValue(j);

                    list.Add(new Equipment() { EquipValue = value, EquipmentType = type });
                }

                _equipments.Add(type, list);
            }
        }

        public void OnGUI(Rect rect)
        {
            Init();

            if (!EditorApplication.isCompiling)
            {
                _sidebarRect.height = Screen.height - 84;

                _clientRect.y = rect.y;
                _clientRect.height = Screen.height;
                _clientRect.width = EditorGUIUtility.currentViewWidth - _clientRect.x;


                _selected = GUILayout.Toolbar(_selected, _names);

                SideBar();

                _currentEquipment = _equipments[(EquipmentType)_selected][_selectedEquipmentIndex];


                if (_currentEquipment != null)
                {
                    DrawEquipmentUI();
                }

                //AddNewValue();

            }
            else
            {
                GUI.Label(new Rect(0, 0, 200, 200), "Compiling! please wait a sec...");
            }

        }

        private void DrawEquipmentUI()
        {
            GUILayout.BeginArea(_clientRect);

            GUILayout.BeginVertical(EditorStyles.helpBox);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Icon", GUILayout.MaxWidth(100));

            var uncachedName_ReMOVE = Utils.GetEquipmentIconName(_currentEquipment.EquipmentType, _currentEquipment.EquipValue);

            var equipmentSprite = (Sprite)EditorGUILayout.ObjectField(_iconAsset.GetSprite(uncachedName_ReMOVE), typeof(Sprite), false, GUILayout.Width(70), GUILayout.Height(70));
            if (equipmentSprite)
            {
                _iconAsset.SetSprite(uncachedName_ReMOVE, equipmentSprite);
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Effect", GUILayout.MaxWidth(100));
            _currentEquipment.Effect = (Effect)EditorGUILayout.EnumPopup(_currentEquipment.Effect);
            GUILayout.EndHorizontal();


            int index = 0;

            GUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label($"Die faces ({_currentEquipment.Dices.Sum(x => x.DieValue)})");



            for (int j = 0; j < _currentEquipment.Dices.Length / 3; j++)
            {
                GUILayout.BeginHorizontal();
                for (int i = 0; i < _currentEquipment.Dices.Length / 2; i++)
                {
                    var value = EditorGUILayout.IntField(_currentEquipment.Dices[index].DieValue);

                    _currentEquipment.Dices[index].DieValue = value;

                    index++;
                }
                GUILayout.EndHorizontal();
            }


            GUILayout.EndVertical();

            GUILayout.EndVertical();

            GUILayout.EndArea();
        }


        private void SideBar()
        {
            var equipmentType = (EquipmentType)_selected;
            var equipmentValueType = Utils.GetEquipmentEnum(equipmentType);

            GUILayout.BeginArea(_sidebarRect, EditorStyles.helpBox);

            GUILayout.BeginHorizontal();
            _newEnumName = GUILayout.TextField(_newEnumName);


            if (GUILayout.Button("Add", GUILayout.MaxWidth(36)))
            {
                var isValidName = !string.IsNullOrEmpty(_newEnumName);

                if (isValidName && EditorUtility.DisplayDialog("Add Value", $"Add new value to {(EquipmentType)_selected}?", "Add", "Cancel"))
                {
                    _equipments[equipmentType].Add(new Equipment() { EquipmentType = equipmentType, EquipValue = Enum.GetValues(equipmentValueType.GetType()).Length });
                    Save();
                    ModifyEnum(equipmentValueType, _newEnumName);
                    _names = Enum.GetNames(typeof(EquipmentType));
                    _newEnumName = string.Empty;

                }

                if (!isValidName)
                {
                    Debug.Log("Select A valid Name");
                }
            }
            GUILayout.EndHorizontal();

            _scroll = GUILayout.BeginScrollView(_scroll);



            var names = Enum.GetNames(equipmentValueType.GetType());

            if (_selectedEquipmentIndex >= names.Length)
            {
                _selectedEquipmentIndex = 0;
            }

            for (int i = 0; i < names.Length; i++)
            {
                GUILayout.BeginHorizontal();

                var backColor = GUI.backgroundColor;

                if (_selectedEquipmentIndex == i)
                {
                    GUI.backgroundColor = Color.cyan;
                }

                if (GUILayout.Button(SplitCamelCase(names[i]), _buttonStyle, GUILayout.Height(30)))
                {
                    _selectedEquipmentIndex = i;

                    var equipmentList = _equipments[equipmentType];

                    _currentEquipment = equipmentList[i];

                    GUIUtility.ExitGUI();
                }

                GUI.backgroundColor = backColor;

                if (names[i] != "Default")
                {
                    if (GUILayout.Button("X", _buttonStyle, GUILayout.Width(30), GUILayout.Height(30)))
                    {
                        if (EditorUtility.DisplayDialog("Remove Value?", $"Remove '{names[i]}' of '{equipmentValueType.GetType().Name}'?", "Remove", "Cancel"))
                        {
                            if (_equipments[equipmentType].Count > i)
                            {
                                _equipments[equipmentType].RemoveAt(i);
                                Save();
                            }

                            ModifyEnum(equipmentValueType, names[i], true);
                        }
                    }
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();
            if (GUILayout.Button("Save Global"))
            {
                Save();
                AssetDatabase.Refresh();
            }

            GUILayout.EndArea();

        }

        private void Save()
        {
            var json = JsonConvert.SerializeObject(_equipments);
            File.WriteAllText(EquipmentJsonPath, json);
        }

        private void ModifyEnum(Enum enumType, string value, bool remove = false)
        {
            var names = Enum.GetNames(enumType.GetType()).ToList();

            if (!remove)
            {
                names.Add(value);
            }
            else
            {
                names.Remove(value);
            }

            UpdateEnum(enumType.GetType().Name, names);

        }

        private int _selectedEquipmentIndex;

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

    }
}
