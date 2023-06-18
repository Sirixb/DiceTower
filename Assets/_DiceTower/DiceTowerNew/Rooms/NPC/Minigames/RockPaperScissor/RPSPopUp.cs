using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using Doozy.Runtime.UIManager.Containers;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RPSPopUp : MonoBehaviour, IPopUp
    {
        [field: SerializeField] public UIContainer UIContainer { get; private set; }
        [field: SerializeField] public Image BlackPanel { get; private set; }
        [SerializeField] public Button continueButton;
        private event Action _onHidePopUp;

        public void Configure()
        {
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(() =>
            {
                continueButton.interactable = false;
                (this as IPopUp)?.Hide(_onHidePopUp);
            });
            continueButton.gameObject.SetActive(false);
            continueButton.interactable = false;
        }

        public void Show()
        {
            (this as IPopUp)?.Show();
            continueButton.gameObject.SetActive(true);
            continueButton.interactable = true;
        }

        public void SubscribeOnHidePopUp(Action onHidePopUp)
        {
            _onHidePopUp += onHidePopUp;
        }
    }
}
