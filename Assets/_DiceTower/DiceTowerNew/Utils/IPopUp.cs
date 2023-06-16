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

            if (onShow is not null)
            { 
                UIContainer.OnHiddenCallback.Event.RemoveAllListeners();
                UIContainer.OnHiddenCallback.Event.AddListener(() => onShow?.Invoke());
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

            if (onHide is not null)
            {
                UIContainer.OnHiddenCallback.Event.RemoveAllListeners();
                UIContainer.OnHiddenCallback.Event.AddListener(() =>
                {
                    BlackPanel?.gameObject.SetActive(false);
                    onHide?.Invoke();
                });
            }

            (_isInstant ? (Action)UIContainer.InstantHide : UIContainer.Hide)?.Invoke();
        }
    }
}
