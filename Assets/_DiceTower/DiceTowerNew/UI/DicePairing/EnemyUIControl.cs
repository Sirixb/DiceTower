using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class EnemyUIControl : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private TextMeshProUGUI _thresholdText;

        public Action OnPairingAction;
        public void OnPairing()
        {
            Debug.Log("click");
            OnPairingAction?.Invoke();
        }

        public void SetThresholdAmount(int value)
        {
            _thresholdText.text = value.ToString();
        }

        public void SetEventCamera(Camera camera)
        {
            _canvas.worldCamera = camera;
        }
    }
}
