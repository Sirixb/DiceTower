using Doozy.Runtime.UIManager.Containers;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public interface IPopUp 
    {
        public Image BlackPanel { get; }
        public UIContainer UIContainer { get; }
        public GameObject gameObject { get; }
        public void Show(Action onShow = null) 
        {
            if (!gameObject.activeInHierarchy)
            {
                gameObject.SetActive(true);
            }

            BlackPanel?.gameObject.SetActive(true);
            UIContainer?.Show();
        }

        public void Hide(Action onHide = null, bool _isInstant = false) 
        {
            if (!gameObject.activeInHierarchy)
            { 
                gameObject.SetActive(true);
            }

            BlackPanel?.gameObject.SetActive(false);
            (_isInstant ? (Action)UIContainer.InstantHide : UIContainer.Hide)?.Invoke();
        }
    }
}
