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
        private IRoomBase _currentRoom;

        private PlayerData _playerData;
        private PoolManager _poolManager;
        private GameAssetsManager _assetDatabase;

        [SerializeField] private TowerMapController _towerMapController;
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Canvas _canvasRoom;

        private RoomsControllersContainer _roomsContainer;
        private ClientMsgSender _clientSender;
        private ScreenManager _screenManager;

        private void Awake()
        {
            _assetDatabase = new GameAssetsManager();

            _poolManager = new PoolManager(_assetDatabase);

            _towerMapController.OnLoadRoom = OnLoadRoom;
        }

        public override void OnInit(ClientMsgSender clientSender, ScreenManager screen)
        {
            _clientSender = clientSender;
            _screenManager = screen;

            _roomsContainer = new RoomsControllersContainer(_clientSender, _mainCamera);

            // this should come from playfab/azure
            _playerData = new PlayerData()
            {
                RunData = new PlayerRunData() { Coins = 12, Life = 10, Intuition = 0, Equipment = new PlayerEquipment() }
            };

            _clientSender.ReqTower(S2C_ReqTower);
        }
        
        private void OnLoadRoom(RoomType roomData)
        {
            _playerData.RunData.Life = 10;

            _clientSender.ReqGeneratedRoom(roomData, S2C_ReqGeneratedRoom);
        }

        private void S2C_ReqTower(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqTower;

            _towerMapController.BuildTower(res);
        }

        private void S2C_ReqGeneratedRoom(S2C_ResponseBase msg)
        {
            var response = msg as S2C_ReqGeneratedRoom;
            
            _currentRoom = _roomsContainer.GetRoom(response.Room.GetType());

            if(_currentRoom != null)
            {
                _towerMapController.HideMap();
                _currentRoom.OnInitialized(_playerData.RunData, response.Room, _poolManager, _canvasRoom, OnRoomActivityFinished);
            }
            else
            {
                Debug.Log("The room for this game doesn't exist");
            }
        }
        
        private void OnRoomActivityFinished(ActivityResultInfo result)
        {
            _currentRoom.UI.ResultControl.ShowResult(result, () => OnContinue(result));
        }

        private void OnContinue(ActivityResultInfo result)
        {
            if (result.IsPlayerWin)
            {
                Debug.Log("Player wins");
                _clientSender.ReqTowerNextFloor((msg) =>
                {
                    var res = msg as S2C_ReqTowerNextFloor;

                    if (res.Success == ErrorCode.Success)
                    {
                        if (!res.IsTowerComplete)
                        {
                            _towerMapController.UpdateRoomTowerNodes(res.FloorIndex);
                            //else if (res.Success == ErrorCode.NoMoreFloorsToLoad)
                            //{
                            //    _clientSender.ReqTower(S2C_ReqTower);
                            //}
                        }
                        else
                        {
                            // Do something if the tower is completed
                            Debug.Log("Tower completed");

                            ShowRunEndUI();
                        }
                    }
                  
                    
                    _currentRoom?.OnClosed();
                    _towerMapController.ShowMap();
                });
                // Bet system.
                // TODO: Give player the coins he won
            }
            else
            {
                _clientSender.ReqRunLost((msg) =>
                {
                    Debug.Log("Player loses");

                    ShowRunEndUI();

                  
                    //--_towerMapController.ShowMap();
                });
            }
        }

        private void ShowRunEndUI()
        {
            _currentRoom?.OnClosed();
            _screenManager.GoTo(ScreenCategory.Home);
        }

        public override void OnExit()
        {

        }

        public void Update()
        {
            if(_currentRoom != null)
            {
                _currentRoom.Update();
            }
        }
    }
}
