using System;
using System.Collections;
using DiceTower;
using UnityEngine;

namespace DiceTowerNew
{
    public class BetUIControl : MonoBehaviour
    {
        [SerializeField] private BetUI _betUI;

        public void Show(MonoBehaviour caller, string titleText = null, string descriptionText = null, (string confirm, string reject)? buttonsText = null, bool isOnlyAcceptingTheBet = false, float delay = 2)
        {
            _betUI.IsOnlyAccepting(isOnlyAcceptingTheBet);
            _betUI.SetTitleText(titleText);
            _betUI.SetDescriptionText(descriptionText);
            _betUI.SetButtonText((buttonsText ?? default).confirm, (buttonsText ?? default).reject);

            _betUI.gameObject.SetActive(false);

            caller.StartCoroutine(WaitToShow(delay));
        }

        private IEnumerator WaitToShow(float delay)
        {
            yield return new WaitForSeconds(delay);

            Debug.Log("Show bet");
            _betUI.gameObject.SetActive(true);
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