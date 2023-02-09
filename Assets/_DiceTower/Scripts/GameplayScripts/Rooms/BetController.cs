using System;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class BetController : MonoBehaviour, IService
    {
        [SerializeField] private BetUI betUI;

        public void Config(string _titleText = null, string _descriptionText = null, bool _isOnlyAcceptingTheBet = false) {
            betUI.IsOnlyAccepting(_isOnlyAcceptingTheBet);
            betUI.SetTitleText(_titleText);
            betUI.SetDescriptionText(_descriptionText);
        }

        public void BindOnAcceptAction(Action<bool> OnBetAccepted) => betUI.OnDetermineBet += OnBetAccepted;
        public void UnBindOnAcceptAction(Action<bool> OnBetAccepted) => betUI.OnDetermineBet -= OnBetAccepted;

        public bool IsReady() => true;
    }
}