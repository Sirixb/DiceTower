using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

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

        public void Init(RoomType[][] roomsData, Action<int, int> onRoomNodeClickCallback)
        {
            _rows.Clear();

            for (int i = 0; i < roomsData.Length; i++)
            {
                var row = Instantiate(_rowPrefab_TEST, _rowsParent).GetComponent<TowerMapRowUI>();

                row.name = "Row: " + (i + 1);

                _rows.Add(row);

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

                    // testing, please remove this.
                    if (room == RoomType.Combat)
                    {
                        nodeTest.SetIcon(_Icons_Test[0], TowerNodeSize.Normal);
                    }
                    else if (room == RoomType.Treasure)
                    {
                        nodeTest.SetIcon(_Icons_Test[1], TowerNodeSize.Normal);
                    }
                    else if (room == RoomType.NPC)
                    {
                        nodeTest.SetIcon(_Icons_Test[2], TowerNodeSize.Normal);
                    }
                    else if (room == RoomType.Trap)
                    {
                        nodeTest.SetIcon(_Icons_Test[3], TowerNodeSize.Normal);
                    }
                }
            }

        }

        public void UpdateNodeLockState(List<(int, int)> lockState)
        {
            for (int i = 0; i < lockState.Count; i++)
            {
                var rowIndex = lockState[i].Item1;
                var roomIndex = lockState[i].Item2;

                var node = _rows[rowIndex].GetNode(roomIndex);

                node.SetUnlockState(true);
            }
        }
    }
}