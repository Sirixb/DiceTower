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
        }

        private void OnDestroy()
        {
            betController.UnBindOnAcceptAction(OnBetAccepted);
        }

        public void InitializeRoom(RoomData roomData, int floor, int roomIndex)
        {
            if (_currentRoom != null)
            {
                RemoveRoomBindings();
            }

            if (roomData == null) return;
            _currentRoom = rooms[(int)roomData.RoomType];
            SetRoomBindings();
            uiHandler.ShowView("Combat");
            _currentRoom.SetRoom(roomData, characterData, roomIndex);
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


        //TODO CHECK IF WE HAVE TO ROLL INDIVIDUAL OR ALL DICES AND THIS IS SERVER SIDE
        public void Battle()
        {
            _currentRoom.Calculate(diceRoller.GetDicesValues());
        }

        private void NextLevel(int roomBeated)
        {
            mapManager.NextLevel(roomBeated);
        }

        private void OnRoomBeated(int roomBeated)
        {
            uiHandler.ShowView("Rewards");
            mapManager.NextLevel(roomBeated);
        }

        private void OnDefeated()
        {
            uiHandler.ShowView("LastChance");
        }
    }
}