using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class TowerMapUI : MonoBehaviour
    {
        [SerializeField] private ScrollRect _scroll;
        [SerializeField] private RectTransform _rowsParent;

        private List<TowerMapRowUI> _rows;

        private void Awake()
        {
            _rows = new List<TowerMapRowUI>();
        }

        public void AddRow(List<RoomBaseData> roomsData)
        {
            for (int i = 0; i < roomsData.Count; i++)
            {
                
            if(roomsData.GetType().IsAssignableFrom(typeof(CombatRoomData)))
            {
               // Icon for combat room
            }
            
            }
        }
    }
}