using Doozy.Runtime.UIManager.Components;
using System;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class BetUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText, descriptionText;
        [SerializeField] private TMP_Text acceptButtonText, rejectButtonText;
        [SerializeField] private UIButton acceptButton, rejectButton;
        public event Action<bool> OnDetermineBet;

        private void Awake()
        {
            acceptButton.onClickEvent.AddListener(Accept);
            rejectButton.onClickEvent.AddListener(Reject);
        }

        public void Configure(Action<bool> onDetermineBet) 
        {
            OnDetermineBet += onDetermineBet;
            acceptButton.interactable = rejectButton.interactable = true;
        }

        public void SetActiveAcceptButton(bool isShowing) 
        {
            acceptButton.gameObject.SetActive(isShowing);
        }

        public void SetActiveRejectButton(bool isShowing) 
        {
            rejectButton.gameObject.SetActive(isShowing);
        }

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
        
        public void SetButtonText(string acceptText, string rejectText)
        {
            acceptButtonText.text = acceptText ?? default;
            rejectButtonText.text = rejectText ?? default;
        }

        private void Accept()
        {
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Combat_IncreasedDifficulty);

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