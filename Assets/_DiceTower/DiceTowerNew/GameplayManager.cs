using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class GameplayManager : GameSystemBase
    {
        private IRoomBase _currentRoom;

        [SerializeField] private TopUIManager _topUIManager;
        [SerializeField] private TowerMapController _towerMapController;
        [SerializeField] private RunActivityResultUIControl _runUIControl;

        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Canvas _canvasRoom;

        private EquipmentDataManager _equipmentDataManager;
        private RoomsControllersContainer _roomsContainer;


        private void Awake()
        {
            _towerMapController.OnLoadRoom = OnLoadRoom;
        }

        public override void OnInit()
        {
            _roomsContainer = new RoomsControllersContainer(ClientSender, _mainCamera);

            ClientSender.ReqTower(S2C_ReqTower);

            _topUIManager?.Configure(ClientSender);
        }

        private void OnLoadRoom(RoomType roomData)
        {
            ClientSender.ReqGeneratedRoom(roomData, S2C_ReqGeneratedRoom);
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
                ClientSender.ReqPlayerRunData((msg) =>
                {
                    _towerMapController.HideMap();
                    _currentRoom.OnInitialized((msg as S2C_PlayerRunData).RunData, response.Room, PoolManager, _canvasRoom, OnRoomActivityFinished);
                });
              
            }
            else
            {
                Debug.Log("The room for this game doesn't exist");
            }
        }

        private void OnRoomActivityFinished(ActivityResult result)
        {
            if (result.IsPlayerWin)
            {
                _currentRoom.UI.ResultControl.ShowResult(result, () => OnWinResult(result));
            }
            else
            {
                ClientSender.ReqRunLost((msg) =>
                {
                    Debug.Log("Player loses");

                    ClientSender.ReqPlayerRunData((msg) =>
                    {
                        var run = new RunActityResultInfo() { RunData = (msg as S2C_PlayerRunData).RunData };

                        ShowRunSummaryUI(run);
                    });
                    //--_towerMapController.ShowMap();
                });
            }
        }

        // After the result is shown and the user clicks continue.
        private void OnWinResult(ActivityResult result)
        {
            //if (result.IsPlayerWin)
            {
                Debug.Log("Player wins");
                ClientSender.ReqTowerNextFloor((msg) =>
                {
                    var res = msg as S2C_ReqTowerNextFloor;

                    if (res.Success == ErrorCode.Success)
                    {
                        if (!res.IsTowerComplete)
                        {
                            _towerMapController.UpdateRoomTowerNodes(res.FloorIndex);
                        
                            _currentRoom?.OnClosed();
                            _towerMapController.ShowMap();
                        }
                        else
                        {
                            // Do something if the tower is completed
                            Debug.Log("Tower completed");

                            ClientSender.ReqPlayerRunData((msg) =>
                            {
                                var run = new RunActityResultInfo() { RunData = (msg as S2C_PlayerRunData).RunData };

                                ShowRunSummaryUI(run);
                            });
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

        private void ShowRunSummaryUI(RunActityResultInfo result)
        {
            _runUIControl.ShowResult(result, () =>
            {
                _currentRoom?.OnClosed();
                ScreenManager.GoTo(ScreenCategory.Home);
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