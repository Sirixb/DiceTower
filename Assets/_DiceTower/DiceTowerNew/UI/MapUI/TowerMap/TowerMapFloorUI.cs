using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class TowerMapFloorUI : MonoBehaviour
    {
        private List<TowerRoomNodeUI> _nodes;

        private void Awake()
        {
            if (_nodes == null)
            {
                _nodes = new List<TowerRoomNodeUI>();
            }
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
        }

        public TowerRoomNodeUI GetNode(int index)
        {
            return _nodes[index];
        }
    }
}
