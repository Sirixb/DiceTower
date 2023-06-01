using System;
using System.Collections;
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
        [SerializeField] private TowerMapFloorUI _rowPrefab_TEST;
        [SerializeField] private ContentSizeFitter _contentSizeFitter;

        private List<TowerMapFloorUI> _floors;

        private void DestroyNodes()
        {
            for (int i = 0; i < _floors.Count; i++)
            {
                Destroy(_floors[i].gameObject);
            }

            _floors.Clear();
        }

        public void Init(TowerFloorInfo[] floorsData, Action<int, int> onRoomNodeClickCallback)
        {
            if (_floors == null)
            {
                _floors = new List<TowerMapFloorUI>();
            }

            DestroyNodes();

            gameObject.SetActive(true);
            for (int i = 0; i < floorsData.Length; i++)
            {
                var row = Instantiate(_rowPrefab_TEST, _rowsParent).GetComponent<TowerMapFloorUI>();

                row.name = "Row: " + (i + 1);

                _floors.Add(row);

                for (int j = 0; j < floorsData[i].RoomTypes.Length; j++)
                {
                    var room = floorsData[i].RoomTypes[j];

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
                    else if (room == RoomType.PVP)
                    {
                        nodeTest.SetIcon(_Icons_Test[3], TowerNodeSize.Normal);
                    }
                    else if (room == RoomType.Boss)
                    {
                        nodeTest.SetIcon(_Icons_Test[4], TowerNodeSize.Big);
                    }
                }
            }

            _contentSizeFitter.gameObject.SetActive(false);


            StartCoroutine(UpdateFitter());
        }

        private IEnumerator UpdateFitter()
        {
            yield return null;
            _contentSizeFitter.gameObject.SetActive(true);
        }

        public void UpdateNodeLockState(TowerFloorInfo[] floorsData, int currentFloorIndex)
        {
            for (int i = 0; i < floorsData.Length; i++)
            {
                for (int j = 0; j < floorsData[i].RoomTypes.Length; j++)
                {
                    var node = _floors[i].GetNode(j);
                    node.SetUnlockState(currentFloorIndex == i);

                }

            }
        }
    }
}