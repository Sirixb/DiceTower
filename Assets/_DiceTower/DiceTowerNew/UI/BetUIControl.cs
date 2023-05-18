using Doozy.Runtime.UIManager.Containers;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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
                    (this as IPopUp)?.Hide();

                IEnumerator HIdeIncreasedView() 
                {
                    yield return new WaitForSecondsRealtime(Consts.WaitToHideIncreaseBetScreen);
                    _increasedBetUIContainer.Hide();
                    (this as IPopUp)?.Hide();
                }
            });
        }

        public void Show(MonoBehaviour caller, string titleText = null, string descriptionText = null, (string confirm, string reject)? buttonsText = null, bool isOnlyAcceptingTheBet = false, float delay = 2f)
        {
            caller.StartCoroutine(WaitToShow(delay));

            _betUI.OnDetermineBet += _isAccepted => {
                if (_isAccepted) 
                { 
                    _increasedBetUIContainer.Show();
                }
            };

            IEnumerator WaitToShow(float delay)
            {
                yield return new WaitForSeconds(delay);

                Debug.Log("Show bet");

                (this as IPopUp)?.Show();

                _betUI.IsOnlyAccepting(isOnlyAcceptingTheBet);
                _betUI.SetTitleText(titleText);
                _betUI.SetDescriptionText(descriptionText);
                _betUI.SetButtonText((buttonsText ?? default).confirm, (buttonsText ?? default).reject);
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