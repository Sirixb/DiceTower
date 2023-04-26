using System.Collections;
using System.Collections.Generic;
using Doozy.Runtime.UIManager.Components;
using UnityEngine;

namespace DiceTower
{
    public class CardBase : MonoBehaviour
    {
        [SerializeField] private UIButton _uiButton;


        public void SetInteractable(bool state)
        {
            _uiButton.interactable = state;
        }
    }
}
