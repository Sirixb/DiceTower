using Doozy.Runtime.UIManager.Components;
using System;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class BetUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText, descriptionText;
        [SerializeField] private UIButton acceptButton, rejectButton;
        public event Action<bool> OnDetermineBet;

        private void Awake()
        {
            acceptButton.onClickEvent.AddListener(Accept);
            rejectButton.onClickEvent.AddListener(Reject);
        }

        public void IsOnlyAccepting(bool onlyAccepting) => rejectButton.gameObject.SetActive(!onlyAccepting);

        public void SetTitleText(string _title)
        {
            titleText.gameObject.SetActive(!string.IsNullOrEmpty(_title));
            titleText.text = _title ?? default;
        }

        public void SetDescriptionText(string _description)
        {
            descriptionText.gameObject.SetActive(!string.IsNullOrEmpty(_description));
            descriptionText.text = _description ?? default;
        }

        private void Accept()
        {
            gameObject.SetActive(false);
            OnDetermineBet?.Invoke(true);
        }

        public void Reject()
        {
            gameObject.SetActive(false);
            OnDetermineBet?.Invoke(false);
        }
    }
}