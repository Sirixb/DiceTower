using Doozy.Runtime.UIManager.Containers;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    /// <summary>
    /// Shows the bet UI, and the double bet UI
    /// NOTE: this script was modified to show only the double bet warning popUp using the doubleBetSlider
    /// </summary>
    public class BetUIControl : MonoBehaviour, IPopUp {
        [field: SerializeField] public UIContainer UIContainer { get; private set; }
        [field: SerializeField] public Image BlackPanel { get; private set; }

        /// <summary>
        /// PopUp UI that shows the bet<br></br>
        /// Used only when <see cref="isShowingDoublePopUps"/> is true
        /// </summary>
        [SerializeField] private BetUI _betUI;

        private void Start() 
        {
            // Configuration of the onDetermined bet event
            _betUI.Configure(_isIncreased =>
            {
                if (_isIncreased)
                {
                    UIContainer.Hide();
                }
                else
                { 
                    (this as IPopUp)?.Hide(isTurningOnUIContainer: false);
                }
            });
        }

        public void BindOnAcceptAction(Action<bool> OnBetAccepted)
        {
            _betUI.OnDetermineBet += OnBetAccepted;
        }

        public void UnBindOnAcceptAction(Action<bool> OnBetAccepted)
        {
            _betUI.OnDetermineBet -= OnBetAccepted;
        }

        public void Show(MonoBehaviour caller, int currentCurrency, Bet bet, string titleText = null, string descriptionText = null, (string confirm, string reject)? buttonsText = null, bool isHiddingAcceptButton = false, bool isHiddingRejectButton = false, float delay = 2f)
        {
            // If the quantity of coins is not enought to double the bet, prepare the UI to show it
            if (currentCurrency - bet.InitialBet < 0)
            {
                titleText = $"Your bet is {bet.InitialBet} gold coins, you don't have the necessary quantity of coins to double the bet";
                isHiddingAcceptButton = true;
                isHiddingRejectButton = false;
                buttonsText = new(default, "Accept");
            }

            caller.StartCoroutine(WaitToShow(delay));

            IEnumerator WaitToShow(float delay)
            {
                yield return new WaitForSeconds(delay);

                Debug.Log("Show bet");

                (this as IPopUp)?.Show();

                _betUI.SetTitleText(titleText);
                _betUI.SetDescriptionText(descriptionText);

                _betUI.SetButtonText((buttonsText ?? default).confirm, (buttonsText ?? default).reject);
                _betUI.SetActiveAcceptButton(!isHiddingAcceptButton);
                _betUI.SetActiveRejectButton(!isHiddingRejectButton);
            }
        }
    }
}