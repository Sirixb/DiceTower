using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using Doozy.Runtime.UIManager.Components;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class MapUILevel : MonoBehaviour
    {
        private int _index;
        private int _layerIndex;
        public event Action<int, int> OnLevelSelected;

        [SerializeField] private TMP_Text roomName;
        [SerializeField] private UIButton roomButton;
        private RoomData _roomData;

        /// <summary>
        /// Sets the level of the map UI
        /// </summary>
        /// <param name="layerIndex">
        public void SetLevel(int layerIndex, int index, RoomData roomData,int currentLayer, bool isActive)
        {
            this._index = index;
            this._layerIndex = layerIndex;
            this._roomData = roomData;
            roomName.text = $"{roomData.RoomType} {layerIndex + 1}";
            roomButton.interactable = isActive;
            if (layerIndex < currentLayer)
            {
                roomName.text = $"completed";
            }
        }
        /// <summary>
        /// Gets the connections of the room
        /// </summary>
        /// <returns>The connections of the room</returns>
        public List<int> GetConnections()
        {
            return _roomData.connections;
        }
        /// <summary>
        /// Sets the level of the map UI
        /// </summary>
        /// <param name="layerIndex">
        public void SelectLevel()
        {
            OnLevelSelected?.Invoke(_layerIndex, _index);
        }
    }
}