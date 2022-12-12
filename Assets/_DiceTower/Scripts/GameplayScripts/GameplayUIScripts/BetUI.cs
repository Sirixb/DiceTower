using System;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class BetUI : MonoBehaviour
    {
        public event Action<bool> OnAcceptButtonPressed;

        public void Accept()
        {
            OnAcceptButtonPressed?.Invoke(true);
        }

        public void Reject()
        {
            OnAcceptButtonPressed?.Invoke(false);
        }
    }
}