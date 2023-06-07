using Doozy.Runtime.Nody;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class UIViewManager : MonoBehaviour
    {
        [SerializeField] private FlowController _flow;

        private void Awake()
        {
           // _flow.flow.activeNode.onStateChanged += (NodeState x) => { x ==  };
        }
    }
}
