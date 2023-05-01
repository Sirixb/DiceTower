using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class EnemyUIControl : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        public Action OnPairingAction;
        public void OnPairing()
        {
            Debug.Log("click");
            OnPairingAction?.Invoke();
        }

        public void SetEventCamera(Camera camera)
        {
            _canvas.worldCamera = camera;
        }
    }
}
