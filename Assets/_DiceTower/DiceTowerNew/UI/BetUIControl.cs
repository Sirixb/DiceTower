using System;
using DiceTower;
using UnityEngine;

namespace DiceTowerNew
{
    public class BetUIControl : MonoBehaviour
    {
        [SerializeField] private BetUI _betUI;

        public void Show(string titleText = null, string descriptionText = null, bool isOnlyAcceptingTheBet = false)
        {
            _betUI.IsOnlyAccepting(isOnlyAcceptingTheBet);
            _betUI.SetTitleText(titleText);
            _betUI.SetDescriptionText(descriptionText);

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