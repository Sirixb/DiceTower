using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class TowerMapFloorUI : MonoBehaviour
    {
        private List<TowerRoomNodeUI> _nodes;
        private HorizontalLayoutGroup horizontalLayoutGroup;

        private void Awake()
        {
            if (_nodes == null)
            {
                _nodes = new List<TowerRoomNodeUI>();
            }
            horizontalLayoutGroup = GetComponent<HorizontalLayoutGroup>();
        }

        public void AddNode(TowerRoomNodeUI node)
        {
            if (_nodes == null)
            {
                _nodes = new List<TowerRoomNodeUI>();
            }

            node.transform.SetParent(transform);
            node.transform.localScale = Vector3.one;

            _nodes.Add(node);

            if (_nodes.Count == 1)
                horizontalLayoutGroup.spacing = 120;
            else
                horizontalLayoutGroup.spacing = 16;
        }

        public TowerRoomNodeUI GetNode(int index)
        {
            return _nodes[index];
        }
    }
}
