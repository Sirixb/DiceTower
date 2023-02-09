using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.Dices;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.GameplayScripts.Rooms;
using _DiceTower.Scripts.Networking;
using Timba.Patterns;
using UnityEngine;
using Random = System.Random;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class GameplayManager : MonoBehaviour, IService
    {
        private Dictionary<RoomType, DiceRoomController> rooms;
        private DiceRoomController _currentRoom;
        private DataBaseManager _dataBaseManager;
        private AssetsManager _assetManager;
        [SerializeField] private MapManager mapManager;
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private BetController betController;
        [SerializeField] private CombatUI combatUI;
        [SerializeField] private DiceRoller diceRoller;
        [SerializeField] private PlayerData playerData;
        private CharacterController _characterController;
        private IRequestHandler _requestHandler;

        void Start()
        {
            TowerMap towerMap = TowerPersistentData.GetTowerMap();
#if UNITY_EDITOR
            if (towerMap == null)
            {
                CreateDummyTower();
            }
#endif
            if (towerMap != null)
            {
                Initialize();
            }
        }

        void Initialize()
        {
            //Invoke(nameof(InitializeRoom), 1);
            betController = ServiceLocator.Instance.GetService<BetController>();
            _dataBaseManager = ServiceLocator.Instance.GetService<DataBaseManager>();
            _assetManager = ServiceLocator.Instance.GetService<AssetsManager>();
            _requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();

            mapManager.InitializeMap(TowerPersistentData.GetTowerMap());
            playerData = TowerPersistentData.GetPlayerData();
            mapManager.OnLevelSelected += InitializeRoom;
            SetBindings();
            if (_characterController == null)
            {
                _characterController = Instantiate(_assetManager.LoadPrefab<CharacterController>("Character1"));
            }
        }

#if UNITY_EDITOR
        [SerializeField] private WeaponSelectionUI weaponSelectionUI;

        [SerializeField] private string towerID = "TowerMap1";

        private void CreateDummyTower()
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("towerName", towerID);
            _requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
            _requestHandler.SendRequest<PlayerTowerProgress>("SelectTower", data, StartBattleCallback);
        }

        private void StartBattleCallback(PlayerTowerProgress obj)
        {
            TowerPersistentData.SetTowerMap(obj);
            Start();
        }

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
            _currentRoom.SetCharacter(_characterController);
            _currentRoom.SetRoom(roomData, playerData, floor, roomIndex);
            diceRoller.ReleaseDices();
            combatUI.ActiveRollDices(false);
        }

        private DiceRoomController GetRoom(RoomType roomType)
        {
            if (rooms == null)
            {
                rooms = new Dictionary<RoomType, DiceRoomController>();
            }

            if (rooms.ContainsKey(roomType))
            {
                return rooms[roomType];
            }
            else
            {
                DiceRoomController room = null;
                switch (roomType)
                {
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

                if (room != null)
                {
                    rooms.Add(roomType, room);
                }
                else
                {
                    Debug.LogError("ROOM TYPE NOT FOUND IN ROOMS");
                }

                return room;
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