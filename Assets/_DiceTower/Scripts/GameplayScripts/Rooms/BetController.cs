using System;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class BetController : MonoBehaviour, IService
    {
        [SerializeField] private BetUI betUI;


        public void BindOnAcceptAction(Action<bool> OnBetAccepted)
        {
            betUI.OnAcceptButtonPressed += OnBetAccepted;
        }

        public void UnBindOnAcceptAction(Action<bool> OnBetAccepted)
        {
            betUI.OnAcceptButtonPressed -= OnBetAccepted;
        }
    
        public bool IsReady()
        {
            return true;
        }
    }
}