using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.Networking;
using _DiceTower.Scripts.Testing;
using _DiceTower.Scripts.Utilities;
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
        protected PoolManager _poolManager;
        protected UIHandler _uiHandler;
        protected BetController betController;
        protected IRequestHandler _requestHandler;
        protected CharacterController _characterController;
        public event Action<int, int> OnVictory;
        public event Action OnDefeated;

        protected virtual void Awake()
        {
            _poolManager = ServiceLocator.Instance.GetService<PoolManager>();
            _uiHandler = ServiceLocator.Instance.GetService<UIHandler>();
            betController = ServiceLocator.Instance.GetService<BetController>();
            _requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
        }


        public virtual void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            _roomIndex = roomIndex;
            _floorIndex = floor;
            _roomData = roomData;
            _playerData = playerData;
        }

        public virtual void SetCharacter(CharacterController characterController)
        {
            _characterController = characterController;
        }

        protected virtual void SetBet()
        {
            // Even if the cost over zero, make a bet
            if (_roomData.betCost <= 0) return;

            _uiHandler.ShowView("Bet");
            betController.Config(
                _descriptionText: $"Bet {_roomData.betCost} coin{(_roomData.betCost > 1 ? "s" : "")} to continue");
            betController.BindOnAcceptAction(AcceptBet);
        }

        /// <summary> Modify this function by subclass </summary>
        protected abstract void AcceptBet(bool isAccepted);

        protected virtual void Victory()
        {
            SendRoomCompleted();
        }

//THIS IS TEMPORAL THE COMPLETED ROOM SHOULD BE CALL SERVER SIDE AND REMOVED FORM PLAYFAB
        private void SendRoomCompleted()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("floor", _floorIndex);
            _requestHandler.SendRequest<CompletedRoomResponse>("CompleteRoom", dictionary, RoomCompleted);
        }

        private void RoomCompleted(CompletedRoomResponse response)
        {
            OnVictory?.Invoke(_roomIndex, response.newFloor);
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