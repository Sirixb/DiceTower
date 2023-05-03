using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace DiceTowerNew
{
    public class GameplayManager : GameSystemBase
    {
        // RoomInfo { Combat, NPC, }
        private IRoomBase _currentRoom;

        private PlayerData _playerData;
        private PoolManager _poolManager;
        private GameAssetsManager _assetDatabase;

        [SerializeField] private Camera _mainCamera;

        [SerializeField] private TowerMapController _towerMapController;


        // TODO: CombatRoomUI should not be here, but requested to another system that gives you UI's
        [SerializeField] private CombatRoomUI _playerUI;

        private ClientMsgSender _clientSender;
        private void Awake()
        {
            _assetDatabase = new GameAssetsManager();

            _poolManager = new PoolManager(_assetDatabase);

            _towerMapController.OnLoadRoom = OnLoadRoom;
        }

        public override void OnInit(ClientMsgSender clientSender)
        {
            _clientSender = clientSender;

            // RPH: this line should not be here.---------------------------
            _currentRoom = new CombatRoomController(_clientSender, _playerUI, _poolManager, _mainCamera);

            clientSender.ReqTower(0, S2C_ReqTower);
        }

       
        private void OnLoadRoom(RoomType roomData)
        {
            _playerData = new PlayerData()
            {
                RunData = new PlayerRunData() { Coins = 12, Life = 10, Intuition = 0, Equipment = new PlayerEquipment() }
            };

            _clientSender.ReqGeneratedRoom(roomData, S2C_ReqGeneratedRoom);
        }

        private void S2C_ReqTower(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqTower;

            _towerMapController.BuildTower(res);
        }

        private void S2C_ReqGeneratedRoom(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqGeneratedRoom;

            // TODO: 1-Get the apropiate controller for the room
            //       2-Initialize.

            _currentRoom.OnInitialized(_playerData.RunData, res.Room, OnRoomActivityFinished);
        }

        private void OnRoomActivityFinished(RoomActivityResult result)
        {
            // TODO: Remove all this, this should has a tunelling to decide what to do depending the result type.
            var test_REMOVE = result as CombatRoomActivityResult;

            if (test_REMOVE.IsPlayerWin)
            {
                Debug.Log("Player wins");

                _currentRoom.OnClosed();
                _towerMapController.ShowMap();
                // Bet system.
                // TODO: Give player the coins he won
            }
            else
            {
                Debug.Log("Player loses");
            }
        }

        public override void OnExit()
        {

        }

        public void Update()
        {

        }

        public int CalculatePlayerBet()
        {
            // Depends on number and types of enemies that are in the room

            return 0;
        }

    }
}
