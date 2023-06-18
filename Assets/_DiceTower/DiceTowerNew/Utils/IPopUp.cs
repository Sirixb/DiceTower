using Doozy.Runtime.UIManager.Containers;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public interface IPopUp 
    {
        public Image BlackPanel { get; }
        public UIContainer UIContainer { get; }
        public GameObject gameObject { get; }
        public async void Show(Action onShow = null) 
        {
            if (!gameObject.activeInHierarchy || !UIContainer.gameObject.activeInHierarchy)
            {
                gameObject.SetActive(true);
                UIContainer?.gameObject.SetActive(true);
                await Task.Yield();
            }

            if (onShow is not null)
            { 
                UIContainer?.OnShowCallback.Event.RemoveAllListeners();
                UIContainer?.OnShowCallback.Event.AddListener(() => onShow?.Invoke());
            }

            BlackPanel?.gameObject.SetActive(true);
            UIContainer?.Show();
        }

        public async void Hide(Action onHide = null, bool _isInstant = false, bool isTurningOnUIContainer = true) 
        {
            if ((!gameObject?.activeInHierarchy ?? false) || (!UIContainer?.gameObject.activeInHierarchy ?? false))
            { 
                gameObject.SetActive(true);

                // If the UIContainer is not active, activate it only if the isTurningOnUIContainer is true (used for the PopUp that are turn off the UIContainer)
                if (isTurningOnUIContainer)
                { 
                    UIContainer.gameObject.SetActive(true);
                }
                await Task.Yield();
            }

            // If the UIContainer is active, subscribe to the OnHiddenCallback event to execute the end of onHide action
            if (UIContainer?.gameObject.activeInHierarchy ?? false)
            {
                UIContainer?.OnHiddenCallback.Event.RemoveAllListeners();
                UIContainer?.OnHiddenCallback.Event.AddListener(() =>
                {
                    BlackPanel?.gameObject.SetActive(false);
                    onHide?.Invoke();
                });
            }
            else 
            {
                BlackPanel?.gameObject.SetActive(false);
                onHide?.Invoke();
            }

            (_isInstant ? (Action)UIContainer.InstantHide : UIContainer.Hide)?.Invoke();
        }
    }
}
