using Doozy.Runtime.UIManager.Containers;
using System;
using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;
using static PixelCrushers.DialogueSystem.DialogueSystemSaver;

namespace DiceTowerNew {
    public class BetUIControl : MonoBehaviour, IPopUp {
        [field: SerializeField] public UIContainer UIContainer { get; private set; }
        [field: SerializeField] public Image BlackPanel { get; private set; }

        [SerializeField] private UIContainer _increasedBetUIContainer;
        [SerializeField] private BetUI _betUI;

        private void Start() 
        {
            _betUI.Configure(_isIncreased => {
                if (_isIncreased) { 
                    UIContainer.Hide();
                    StartCoroutine(HIdeIncreasedView());
                }

                else
                    (this as IPopUp)?.Hide(isTurningOnUIContainer: false);

                IEnumerator HIdeIncreasedView() 
                {
                    yield return new WaitForSecondsRealtime(Consts.WaitToHideIncreaseBetScreen);
                    _increasedBetUIContainer.Hide();
                    (this as IPopUp)?.Hide(isTurningOnUIContainer: false);
                }
            });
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

            _betUI.OnDetermineBet += _isAccepted => {
                {
                    if (_isAccepted) 
                    { 
                        _increasedBetUIContainer.Show();
                    }
                }
            };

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


        public void BindOnAcceptAction(Action<bool> OnBetAccepted) 
        { 
            _betUI.OnDetermineBet += OnBetAccepted; 
        }

        public void UnBindOnAcceptAction(Action<bool> OnBetAccepted)
        {
            _betUI.OnDetermineBet -= OnBetAccepted;
        }

        public bool IsReady() => true;
    }
}