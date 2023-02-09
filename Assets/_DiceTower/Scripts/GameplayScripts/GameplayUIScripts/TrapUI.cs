using System;
using _DiceTower.Scripts.DataClasses;
using Doozy.Runtime.UIManager.Components;
using Timba.Patterns;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class TrapUI : MonoBehaviour
    {
        [SerializeField] private TrapUIButton[] options;
        [SerializeField] private TMP_Text message;
        public event Action<int> OnTileSelected;
        private AssetsManager _assetsManager;
        private const string TRAP_SPRITES = "TrapSprites";

        [SerializeField] private Color darkColor;
        [SerializeField] private Color lightColor;

        public void Awake()
        {
            _assetsManager = ServiceLocator.Instance.GetService<AssetsManager>();
        }

        public void SelectTile(int option)
        {
            OnTileSelected?.Invoke(option);
        }

        public void ShowResults(TrapFloor floor, string message)
        {
            this.message.text = message;
            if (floor?.Traps == null || floor.Traps.Length != options.Length) return;
            for (int i = 0; i < options.Length; i++)
            {
                options[i].SetResult(_assetsManager.LoadSprite(TRAP_SPRITES, floor.Traps[i].ToString(), false));
            }
        }

        public void Clean(int step)
        {
            message.text = "";
            for (int i = 0; i < options.Length; i++)
            {
                options[i].Clean();
                bool isDark = step % 2 == 0 ? i % 2 != 0 : i % 2 == 0;
                Color color = isDark ? darkColor : lightColor;
                options[i].SetColor(color);
            }
        }
    }
}