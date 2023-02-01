using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.Networking;
using _DiceTower.Scripts.Testing;
using PlayFab.CloudScriptModels;
using Timba.Patterns;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    public abstract class DiceRoomController : MonoBehaviour
    {
        protected RoomData _roomData;
        protected PlayerData _playerData;
        protected int _roomIndex;
        protected int _floorIndex;
        protected UIHandler _uiHandler;
        protected RequestHandler _requestHandler;
        public event Action OnShowBet;
        public event Action<int> OnVictory;
        public event Action OnDefeated;

        protected virtual void Start()
        {
            _uiHandler = ServiceLocator.Instance.GetService<UIHandler>();
            _requestHandler = ServiceLocator.Instance.GetService<RequestHandler>();
        }

        public virtual void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            _roomIndex = roomIndex;
            _floorIndex = floor;
            _roomData = roomData;
        }

        public abstract void AcceptBet(bool isAccepted);

        protected virtual void SetBet()
        {
            OnShowBet?.Invoke();
        }

        protected virtual void Victory()
        {
            if (TestingDiceTower.Instance.isServerLess)
            {
                OnVictory?.Invoke(_roomIndex);
                return;
            }

            SendRoomCompleted();
        }
        
//THIS IS TEMPORAL THE COMPLETED ROOM SHOULD BE CALL SERVER SIDE AND REMOVED FORM PLAYFAB
        private void SendRoomCompleted()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("floor", _floorIndex);
            _requestHandler.SendRequest("CompleteRoom", dictionary, RoomCompleted);
        }

        private void RoomCompleted(ExecuteFunctionResult obj)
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