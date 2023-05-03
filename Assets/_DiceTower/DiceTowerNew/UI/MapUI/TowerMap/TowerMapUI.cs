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

        // Delete this two
        [SerializeField] private RectTransform _levelNode_TEST;
        [SerializeField] private Sprite[] _Icons_Test;
        [SerializeField] private TowerMapRowUI _rowPrefab_TEST;

        private List<TowerMapRowUI> _rows;

        private void Awake()
        {
            _rows = new List<TowerMapRowUI>();
        }

        public void Init(RoomBaseData[][] roomsData, Action<int, int> onRoomNodeClickCallback)
        {
            for (int i = 0; i < roomsData.Length; i++)
            {
                var row = Instantiate(_rowPrefab_TEST, _rowsParent).GetComponent<TowerMapRowUI>();

                row.name = "Row: " + (i + 1);

                for (int j = 0; j < roomsData[i].Length; j++)
                {
                    var room = roomsData[i][j];

                    var nodeTest = Instantiate(_levelNode_TEST).GetComponent<TowerRoomNodeUI>();
                    row.AddNode(nodeTest);


                    var rowIndex = i;
                    var roomIndex = j;

                    nodeTest.OnClick = () =>
                    {
                        onRoomNodeClickCallback(rowIndex, roomIndex);
                    };

                    if (room.GetType().IsAssignableFrom(typeof(CombatRoomData)))
                    {
                        nodeTest.SetIcon(_Icons_Test[0], TowerNodeSize.Normal);
                    }
                    else if (room.GetType().IsAssignableFrom(typeof(TreasureRoomData)))
                    {
                        nodeTest.SetIcon(_Icons_Test[1], TowerNodeSize.Normal);
                    }
                    else if (room.GetType().IsAssignableFrom(typeof(NPCRoomData)))
                    {
                        nodeTest.SetIcon(_Icons_Test[2], TowerNodeSize.Normal);
                    }
                    else if (room.GetType().IsAssignableFrom(typeof(TrapRoomData)))
                    {
                        nodeTest.SetIcon(_Icons_Test[3], TowerNodeSize.Normal);
                    }
                }
            }

        }
    }
}