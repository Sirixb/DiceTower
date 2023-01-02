using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.Dices;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using Timba.Patterns;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class RoomManager : MonoBehaviour, IService
    {
        [SerializeField] private List<DiceRoomController> rooms;
        private DiceRoomController _currentRoom;
        [SerializeField] private MapManager mapManager;
        [SerializeField] private GameplayUIHandler uiHandler;
        [SerializeField] private BetController betController;
        [SerializeField] private CombatUI combatUI;
        [SerializeField] private DiceRoller diceRoller;
        [SerializeField] private CharacterData characterData;

        private List<int> _currentDiceValues;

        void Start()
        {
            //Invoke(nameof(InitializeRoom), 1);
            betController = ServiceLocator.Instance.GetService<BetController>();
            mapManager.InitializeMap();
            mapManager.OnLevelSelected += InitializeRoom;
            SetBindings();
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                uiHandler.ShowView("Combat");
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                uiHandler.ShowView("Bet");
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                uiHandler.ShowView("Map");
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                uiHandler.ShowView("Rewards");
            }
        }

        private void SetBindings()
        {
            betController.BindOnAcceptAction(OnBetAccepted);
            combatUI.OnRollDiceButton += RollDices;
        }

        private void OnDestroy()
        {
            betController.UnBindOnAcceptAction(OnBetAccepted);
        }

        public void InitializeRoom(RoomData roomData)
        {
            if (_currentRoom != null)
            {
                RemoveRoomBindings();
            }

            if (roomData == null) return;
            _currentRoom = rooms[(int)roomData.RoomType];
            SetRoomBindings();
            uiHandler.ShowView("Combat");
            _currentRoom.SetRoom(roomData, characterData);
            diceRoller.ReleaseDices();
            combatUI.ActiveRollDices(false);
        }

        private void SetRoomBindings()
        {
            _currentRoom.OnShowBet += ShowBet;
            _currentRoom.OnVictory += OnRoomBeated;
            _currentRoom.OnDefeated += OnDefeated;
        }

        private void RemoveRoomBindings()
        {
            _currentRoom.OnShowBet -= ShowBet;
            _currentRoom.OnVictory -= OnRoomBeated;
            _currentRoom.OnDefeated -= OnDefeated;
        }

        private void ShowBet()
        {
            uiHandler.ShowView("Bet");
        }

        public void OnBetAccepted(bool isAccepted)
        {
            uiHandler.ShowView("Combat");
            _currentRoom.AcceptBet(isAccepted);
            combatUI.ActiveRollDices(true);
        }

        public bool IsReady()
        {
            return true;
        }

        private void RollDices()
        {
            //TODO REMOVE THIS, THIS IS JUST FOR LOCAL TESTING PURPOSES
            _currentDiceValues = new List<int>();
            for (int i = 0; i < _currentRoom.GetEnemiesAmount(); i++)
            {
                int value = 1;
                value = UnityEngine.Random.Range(1, 7);
                _currentDiceValues.Add(value);
            }

            diceRoller.SetDices(_currentDiceValues);
            diceRoller.Roll();
            Invoke(nameof(ShowDiceValue), 2);
            //Invoke(nameof(Calculate), 4);
        }

        private void ShowDiceValue()
        {
            _currentRoom.ShowDiceValues(_currentDiceValues.ToArray());
        }

        private void OnDiceOrderChanged(List<int> newOrder)
        {
            _currentDiceValues = newOrder;
        }

        //TODO CHECK IF WE HAVE TO ROLL INDIVIDUAL OR ALL DICES AND THIS IS SERVER SIDE
        public void Battle()
        {
            _currentRoom.Calculate(diceRoller.GetDicesValues());
        }

        private void NextLevel()
        {
            mapManager.NextLevel();
        }

        private void OnRoomBeated()
        {
            uiHandler.ShowView("Rewards");
            mapManager.NextLevel();
        }

        private void OnDefeated()
        {
            uiHandler.ShowView("LastChance");
        }
    }
}