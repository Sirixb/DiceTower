using System;
using System.Collections.Generic;
using System.Linq;
using DiceTower.Dices;
using DiceTower.Minigames;
using DiceTowerNew;
using UnityEngine;
using Random = System.Random;
using AbstractCharacterController = DiceTowerNew.AbstractCharacterController;

namespace DiceTower
{
    public class GameplayManager_Old : MonoBehaviour
    {
        private Dictionary<RoomType, RoomBase_old> rooms;
        private List<MinigameController> minigames;
        private RoomBase_old _currentRoom;
        private MinigameController _minigameController;
        private DataBaseManager _dataBaseManager;

        [SerializeField] private MapManager mapManager;
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private BetUIControl betController;
        [SerializeField] private CombatUI combatUI;
        [SerializeField] private DiceRoller diceRoller;
        [SerializeField] private PlayerData playerData;
        [SerializeField] private PoolManager _poolManager;

        private AssetsManager _assetManager;
        private AbstractCharacterController _characterController;
        private IRequestHandler _requestHandler;

        private void Start()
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

        public void InitDependencies(GameplayDependencies dependencies)
        {

            //betController = ServiceLocator.Instance.GetService<BetController>();
            //_dataBaseManager = ServiceLocator.Instance.GetService<DataBaseManager>();
            //_assetManager = ServiceLocator.Instance.GetService<AssetsManager>();
            //_requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();

            betController = dependencies.BetController;
            _dataBaseManager = dependencies.DatabaseManager;
            _assetManager = dependencies.AssetManager;
            _requestHandler = dependencies.RequestHandler;

            _poolManager.InitDependencies(_assetManager);
        }


        public void Initialize()
        {
            minigames = new List<MinigameController>(GetComponentsInChildren<MinigameController>());


            mapManager.InitializeMap(TowerPersistentData.GetTowerMap());
            //TODO Change this to get PlayerData from somewhere (Currently set on GameplayManager)
            //playerData = TowerPersistentData.GetPlayerData();
            mapManager.OnLevelSelected += InitializeRoom;
            SetBindings();
            if (_characterController == null)
            {
                _characterController = Instantiate(_assetManager.LoadPrefab<AbstractCharacterController>("Character1"));
            }
        }


#if UNITY_EDITOR
        [SerializeField] private WeaponSelectionUI weaponSelectionUI;
        [SerializeField] private string towerID = "TowerMap6";
        private void CreateDummyTower()
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("towerName", towerID);
            //_requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
            _requestHandler.SendRequest<PlayerTowerProgress>("SelectTower", data, StartCallback);
        }

        private void StartCallback(PlayerTowerProgress obj)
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
            _currentRoom.InitDependencies(_poolManager, uiHandler, betController, _requestHandler, _assetManager, _dataBaseManager);

            SetRoomBindings();
            _currentRoom.SetCharacter(_characterController);
            _currentRoom.SetRoom(roomData, playerData, floor, roomIndex);
            ConfigureMinigame(roomData.RoomType);

            diceRoller.ReleaseDices();
            combatUI.ActiveRollDices(false);

            _currentRoom.PlayRoom();
        }

        private RoomBase_old GetRoom(RoomType roomType)
        {
            if (rooms == null)
            {
                rooms = new Dictionary<RoomType, RoomBase_old>();
            }

            if (rooms.ContainsKey(roomType))
            {
                return rooms[roomType];
            }
            else
            {
                RoomBase_old room = null;
                switch (roomType)
                {
                    case RoomType.Combat:
                        room = GetComponentInChildren<CombatRoom_old>();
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
                        room = GetComponentInChildren<CombatRoom_old>();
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

        /// <summary> Get and configure the room with a minigame selected randomly </summary>
        /// <param name="_roomType"></param>
        /// <returns>The IMinigame component attached to this room </returns>
        private IMinigame ConfigureMinigame(RoomType _roomType)
        {
            var roomMinigame = _currentRoom.GetComponent<IMinigame>();

            if (roomMinigame != null) roomMinigame.SetController(GetMinigameController());
            else Debug.LogWarning($"<color=red>Couldn't get the {nameof(RoomBase_old)} the current room ({_currentRoom.name})</color>");

            return roomMinigame;

            MinigameController GetMinigameController()
            {
                if (roomMinigame is null or { MinigameData: null or { minigameEnumName: null } })
                {
                    Debug.LogWarning($"<color=red>The minigameController, MinigameData or the mingameType are null</color>");
                    return null;
                }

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
            _currentRoom.OnVictory += OnRoomBeated;
            _currentRoom.OnDefeated += OnDefeated;
            _currentRoom.OnResetRoom += OnReset;
        }

        private void RemoveRoomBindings()
        {
            _currentRoom.OnVictory -= OnRoomBeated;
            _currentRoom.OnDefeated -= OnDefeated;
            _currentRoom.OnResetRoom -= OnReset;

        }

        public void OnBetAccepted(bool isAccepted)
        {
            uiHandler.ShowView("Combat");
            //_currentRoom.AcceptBet(isAccepted); // TODO: call it since CombatRoom
            combatUI.ActiveRollDices(true);
        }

        public bool IsReady()
        {
            return true;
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

        private void OnReset()
        {
            mapManager.OnLevelSelected -= InitializeRoom;
            TowerMap towerMap = TowerPersistentData.GetTowerMap();
            towerMap = null;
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
            uiHandler.ShowView("Map");
        }

    }
}