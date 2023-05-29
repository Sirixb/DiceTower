
using UnityEditor;
using UnityEngine;

namespace DiceTowerEditor
{
    public class DiceTowerDataEditor : EditorWindow
    {
        private IScreenEditor[] _screens;
        private int _selected;

        private string[] _menus;

        public static void OnOpen()
        {
            var window = GetWindow<DiceTowerDataEditor>();
            window.Show();
            window.titleContent = new GUIContent("Equipment Editor");
        }

        private void OnEnable()
        {
            _screens = new IScreenEditor[]
            {
                new EquipmentDiceScreen(),
                new EquipmentUpgradeScreen()
            };

            _menus = new string[_screens.Length];

            for (int i = 0; i < _screens.Length; i++)
            {
                _screens[i].OnEnable();
                _menus[i] = _screens[i].Name;
            }
        }

        private void OnGUI()
        {
            _selected = GUILayout.Toolbar(_selected, _menus);
            var rect = new Rect(0, 22, EditorGUIUtility.currentViewWidth, Screen.height);

            GUILayout.BeginArea(rect, EditorStyles.helpBox);
            _screens[_selected].OnGUI(rect);

            GUILayout.EndArea();
        }
    }
}