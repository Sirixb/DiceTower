using System;
using System.Collections.Generic;
using System.Linq;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.Dices;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.GameplayScripts.Rooms;
using Timba.Patterns;
using UnityEngine;
using Random = System.Random;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class GameplayManager : MonoBehaviour, IService
    {
        private Dictionary<RoomType, DiceRoomController> rooms;
        private List<MinigameController> minigames;
        private DiceRoomController _currentRoom;
        private MinigameController _minigameController;
        private DataBaseManager _dataBaseManager;

        [SerializeField] private MapManager mapManager;
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private BetController betController;
        [SerializeField] private CombatUI combatUI;
        [SerializeField] private DiceRoller diceRoller;
        [SerializeField] private PlayerData playerData;

        private void Awake() {
            minigames = new List<MinigameController>(GetComponentsInChildren<MinigameController>());

            betController = ServiceLocator.Instance.GetService<BetController>();
            _dataBaseManager = ServiceLocator.Instance.GetService<DataBaseManager>();
        }

        private void Start()
        {
            //Invoke(nameof(InitializeRoom), 1);
            
            mapManager.InitializeMap(TowerPersistentData.GetTowerMap());
            playerData = TowerPersistentData.GetPlayerData();
            mapManager.OnLevelSelected += InitializeRoom;
            SetBindings();
        }

#if UNITY_EDITOR
        [SerializeField] private WeaponSelectionUI weaponSelectionUI;

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                uiHandler.ShowView("WeaponSelection");
                Dice[] diceArray = GetRandomWeapons(3);
                weaponSelectionUI.OnWeaponSelected -= AddWeaponToPlayer;
                weaponSelectionUI.OnWeaponSelected += AddWeaponToPlayer;
                weaponSelectionUI.ShowWeaponCards(diceArray);
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                uiHandler.ShowView("Combat");
            }
        }

        private void AddWeaponToPlayer(Dice dice)
        {
            uiHandler.ShowView("Combat");
            //playerData.equippedDices.Add(dice.id);
        }

        private Dice[] GetRandomWeapons(int amount)
        {
            Dice[] diceArray = new Dice[amount];
            Dice[] allDices = _dataBaseManager.GetAllDices().dices;
            for (int i = 0; i < amount; i++)
            {
                diceArray[i] = allDices[UnityEngine.Random.Range(0, allDices.Length)];
            }

            return diceArray;
        }
#endif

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
            _currentRoom = GetRoom(roomData.RoomType);
            SetRoomBindings();
            _currentRoom.SetRoom(roomData, playerData, floor, roomIndex);
            ConfigureMinigame(roomData.RoomType);

            diceRoller.ReleaseDices();
            combatUI.ActiveRollDices(false);
        }

        private DiceRoomController GetRoom(RoomType roomType) {
            if (rooms == null) {
                rooms = new Dictionary<RoomType, DiceRoomController>();
            }

            if (rooms.ContainsKey(roomType)) {
                return rooms[roomType];
            } else {
                DiceRoomController room = null;
                switch (roomType) {
                    case RoomType.Combat:
                        room = GetComponentInChildren<CombatRoom>();
                        break;
                    case RoomType.NPC:
                        room = GetComponentInChildren<NPCRoom>();
                        break;
                    case RoomType.Trap:
                        room = GetComponentInChildren<TrapRoom>();
                        break;
                    case RoomType.Treasure:
                        room = GetComponentInChildren<TreasureRoom>();
                        break;
                    case RoomType.Pvp:
                        room = GetComponentInChildren<PvPRoom>();
                        break;
                    case RoomType.Boss:
                        room = GetComponentInChildren<CombatRoom>();
                        break;
                }

                if (room != null) {
                    rooms.Add(roomType, room);
                } else {
                    Debug.LogError("ROOM TYPE NOT FOUND IN ROOMS");
                }

                return room;
            }
        }

        /// <summary> Get and configure the room with a minigame selected randomly </summary>
        /// <param name="_roomType"></param>
        /// <returns>The IMinigame component attached to this room </returns>
        private IMinigame ConfigureMinigame(RoomType _roomType) {
            var roomMinigame = _currentRoom.GetComponent<IMinigame>();

            if (roomMinigame != null) { 
                roomMinigame.SetMinigame(_roomType);
                roomMinigame.SetController(GetMinigameController());
            }
            else Debug.LogWarning($"<color=red>Couldn't get the {nameof(DiceRoomController)} the current room ({_currentRoom.name})</color>");
            
            return roomMinigame;

            MinigameController GetMinigameController() { 
                var searchedMinigameController = GetComponentsInChildren<MinigameController>()
                    ?.FirstOrDefault(x => x.MinigameType.ToString() == roomMinigame.MinigameData.minigameEnumName);

                if (searchedMinigameController == null)
                    Debug.LogWarning($"<color=red>Couldn't get the MinigameController with type {roomMinigame.MinigameData.minigameEnumName} inside {name}</color>");

                return searchedMinigameController;
            }
        }
        private void SetRoomBindings()
        {
            RemoveRoomBindings();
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

        private void OnRoomBeated(int roomBeated, int nextFloor)
        {
            uiHandler.ShowView("Rewards");
            mapManager.NextLevel(roomBeated, nextFloor);
        }

        private void OnDefeated()
        {
            uiHandler.ShowView("LastChance");
        }
    }
}