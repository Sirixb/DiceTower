using DiceTowerNew;
using System;
using System.Collections.Generic;
using UnityEngine;
using AbstractCharacterController = DiceTowerNew.AbstractCharacterController;

namespace DiceTower
{
    [Obsolete]
    public abstract class RoomBase_old : MonoBehaviour
    {
        protected RoomData _roomData;
        protected PlayerData _playerData;
        protected int _roomIndex;
        protected int _floorIndex;
        protected PoolManager _poolManager;
        protected UIHandler _uiHandler;
        protected BetUIControl _betController;
        protected IRequestHandler _requestHandler;
        protected AbstractCharacterController _characterController;
        public event Action<int, int> OnVictory;
        public event Action OnDefeated;
        public event Action OnResetRoom;

        protected AssetsManager AssetManager { get; private set; }
        protected DataBaseManager DatabaseManager { get; private set; }
        // The constant keys used by the minigames to get the respective information 
        #region RoomVariables Keys
        public const string CHARACTER_CONTROLLER_KEY = "CharacterController";
        #endregion RoomVariables Keys

        protected virtual void Awake()
        {
            //_poolManager = ServiceLocator.Instance.GetService<PoolManager>();
            //_uiHandler = ServiceLocator.Instance.GetService<UIHandler>();
            //_betController = ServiceLocator.Instance.GetService<BetController>();
            //_requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
        }

        public virtual void InitDependencies(PoolManager poolManager, 
            UIHandler uiHandler, 
            BetUIControl betController, 
            IRequestHandler requestHandler, 
            AssetsManager assetManager,
            DataBaseManager databaseManager)
        {
            _poolManager = poolManager;
            _uiHandler = uiHandler;
            _betController = betController;
            _requestHandler = requestHandler;

            AssetManager = assetManager;
            DatabaseManager = databaseManager;
        }

        public virtual void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            _roomIndex = roomIndex;
            _floorIndex = floor;
            _roomData = roomData;
            _playerData = playerData;
        }

        public virtual void SetCharacter(AbstractCharacterController characterController)
        {
            _characterController = characterController;
        }

        protected virtual void SetBet()
        {
            // Even if the cost over zero, make a bet
            if (_roomData.betCost <= 0) return;

            _uiHandler.ShowView("Bet");
            //_betController.Show(
            //    descriptionText: $"Bet {_roomData.betCost} coin{(_roomData.betCost > 1 ? "s" : "")} to continue");
            //_betController.BindOnAcceptAction(AcceptBet);
        }

        public abstract void PlayRoom();

        /// <summary> Modify this function by subclass </summary>
        protected abstract void AcceptBet(bool isAccepted);

        /// <summary> Call a request to complete the room and remove it from playfab </summary>
        protected virtual void CompleteRoom() =>
            _requestHandler.SendRequest<CompletedRoomResponse>(
                "CompleteRoom",
                new Dictionary<string, object>() { ["floor"] = _floorIndex },
                RoomCompleted);

        private void RoomCompleted(CompletedRoomResponse response)
        {
            OnVictory?.Invoke(_roomIndex, response.newFloor);
        }


        protected virtual void Defeated()
        {
            OnDefeated?.Invoke();
        }

        protected virtual void ResetRoom()
        {
            OnResetRoom?.Invoke();
        }

        public virtual void ShowDiceValues(List<DiceResponse> diceResponses)
        {
        }
    }
}