using System;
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

        public void SetLevel(int index, RoomData roomData, int currentRoom)
        {
            this.index = index;
            roomName.text = $"{roomData.RoomType} {index + 1}";
            roomButton.interactable = index == currentRoom;
            if (index<currentRoom)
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