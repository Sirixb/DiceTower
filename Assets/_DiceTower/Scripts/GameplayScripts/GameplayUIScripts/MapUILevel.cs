using System;
using _DiceTower.Scripts.DataClasses;
using Doozy.Runtime.UIManager.Components;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class MapUILevel : MonoBehaviour
    {
        private int index;

        public event Action<int> OnLevelSelected;

        [SerializeField] private TMP_Text roomName;
        [SerializeField] private UIButton roomButton;

        public void SetLevel( int layerIndex, int index, RoomData roomData, int currentLayer)
        {
            this.index = index;
            roomName.text = $"{roomData.RoomType} {layerIndex + 1}";
            roomButton.interactable = layerIndex==currentLayer;
            if (layerIndex<currentLayer)
            {
                roomName.text = $"completed";
            }
        }

        public void SelectLevel()
        {
            OnLevelSelected?.Invoke(index);
        }
    }
}