using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace DiceTowerNew
{
    public class GameplayManager : GameSystemBase
    {
        // RoomInfo { Combat, NPC, }
        private IRoomBase _combatRoom;

        private PlayerData _playerData;
        private PoolManager _poolManager;
        private GameAssetsManager _assetDatabase;

        [SerializeField] private Camera _mainCamera;

        // TODO: This should not be here, but requested to another system that gives you UI's
        [SerializeField] private CombatRoomUI _playerUI;
        [SerializeField] private TowerMapController _towerMapController;

        public GameplayManager()
        {
            _assetDatabase = new GameAssetsManager();

            _poolManager = new PoolManager(_assetDatabase);
        }

        public override void OnInit(ClientMsgSender clientSender)
        {
            _combatRoom = new CombatRoomController(clientSender, _playerUI, _poolManager, _mainCamera);

            _playerData = new PlayerData()
            {
                RunData = new PlayerRunData() { Coins = 12, Life = 10, Intuition = 0, Equipment = new PlayerEquipment() }
            };

            clientSender.ReqTower(0, S2C_ReqTower);
        }

        private void S2C_ReqTower(S2C_ResponseBase response)
        {
            var res = response as S2C_ReqTower;

            _towerMapController.BuildTower(res.RoomsPerRow);

            //--_combatRoom.OnInitialized(_playerData.RunData, res.RoomsPerRow[0][1], OnRoomActivityFinished);
        }

        private void OnRoomActivityFinished(RoomActivityResult result)
        {
            // TODO: Remove all this, this should has a tunelling to decide what to do depending the result type.
            var test_REMOVE = result as CombatRoomActivityResult;

            if (test_REMOVE.IsPlayerWin)
            {
                Debug.Log("Player wins");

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
