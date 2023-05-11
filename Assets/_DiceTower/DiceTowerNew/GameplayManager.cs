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

        [SerializeField] private TopUIManager _topUIManager;
        [SerializeField] private TowerMapController _towerMapController;
        [SerializeField] private RunActivityResultUIControl _runUIControl;

        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Canvas _canvasRoom;

        private RoomsControllersContainer _roomsContainer;
        private ClientMsgSender _clientSender;
        private ScreenManager _screenManager;

        private PlayerRunData _runData;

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
                Coins = Consts.StartingPlayerCoins,
                Life = Consts.StartingPlayerLife,
            };

            // this should come from playfab/azure
            _runData = new PlayerRunData()
            {
                TotalCoinsObtained = _playerData.Coins,
                Life = _playerData.Life + 0, // this must change in case the player increases the starting life
                Equipment = new PlayerEquipment()
            };

            _clientSender.ReqTower(S2C_ReqTower);

            _topUIManager?.Configure(clientSender);
        }

        private void OnLoadRoom(RoomType roomData)
        {
            // remove this--------------
            _runData.Life = Consts.MaxPlayerLife;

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

            if (_currentRoom != null)
            {
                _towerMapController.HideMap();
                _currentRoom.OnInitialized(_runData, response.Room, _poolManager, _canvasRoom, OnRoomActivityFinished);
            }
            else
            {
                Debug.Log("The room for this game doesn't exist");
            }
        }

        private void OnRoomActivityFinished(ActivityResultInfo result)
        {
            if (result.IsPlayerWin)
            {
                _currentRoom.UI.ResultControl.ShowResult(result, () => OnWinResult(result));
            }
            else
            {
                _clientSender.ReqRunLost((msg) =>
                {
                    Debug.Log("Player loses");

                    ShowRunSummaryUI(result);
                    //--_towerMapController.ShowMap();
                });
            }
        }

        // After the result is shown and the user clicks continue.
        private void OnWinResult(ActivityResultInfo result)
        {
            //if (result.IsPlayerWin)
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

                            _currentRoom?.OnClosed();
                            _towerMapController.ShowMap();
                        }
                        else
                        {
                            // Do something if the tower is completed
                            Debug.Log("Tower completed");

                            ShowRunSummaryUI(result);

                            return;
                        }
                    }
                    else
                    {
                        Debug.LogError("Cannot have next floor, terminal error");
                    }

                });
                // Bet system.
                // TODO: Give player the coins he won
            }
            //else
            //{
            //    _clientSender.ReqRunLost((msg) =>
            //    {
            //        Debug.Log("Player loses");

            //        ShowRunEndUI(result);
            //        //--_towerMapController.ShowMap();
            //    });
            //}
        }

        private void ShowRunSummaryUI(ActivityResultInfo currentActivityResult)
        {
            _currentRoom.UI.ResultControl.HideResults();
            var runResult = new RunActivityResultInfo()
            {
                // since the last activity will determine when the run ends, is fine to use its player win status
                IsPlayerWin = currentActivityResult.IsPlayerWin,
                TotalCoinsCollected = _runData.TotalCoinsObtained,
                TotalEnemiesBeaten = _runData.TotalEnemiesBeaten,
                Rewards = null,
                Resources = null
            };

            _runUIControl.ShowResult(runResult, () =>
            {
                _currentRoom?.OnClosed();
                _screenManager.GoTo(ScreenCategory.Home);
            });
        }

        public override void OnExit()
        {

        }

        public void Update()
        {
            if (_currentRoom != null)
            {
                _currentRoom.Update();
            }
        }
    }
}