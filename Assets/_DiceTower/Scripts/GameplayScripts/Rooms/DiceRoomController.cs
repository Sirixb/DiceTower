using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using Timba.Patterns;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    public abstract class DiceRoomController : MonoBehaviour
    {
        protected RoomData _roomData;
        protected PlayerData _playerData;
        protected int _roomIndex;
        protected UIHandler _uiHandler;
        public event Action OnShowBet;
        public event Action<int> OnVictory;
        public event Action OnDefeated;

        protected virtual void Start()
        {
            _uiHandler = ServiceLocator.Instance.GetService<UIHandler>();
        }

        public abstract void SetRoom(RoomData roomData, PlayerData playerData, int roomIndex);

        public abstract void AcceptBet(bool isAccepted);

        protected virtual void SetBet()
        {
            OnShowBet?.Invoke();
        }

        protected virtual void Victory()
        {
            OnVictory?.Invoke(_roomIndex);
        }

        protected virtual void Defeated()
        {
            OnDefeated?.Invoke();
        }

        //THIS IS MADE BY SERVER
        public abstract void Calculate(List<int> ints);
        public abstract int GetEnemiesAmount();

        public virtual void ShowDiceValues(int[] toArray)
        {
        }
    }
}