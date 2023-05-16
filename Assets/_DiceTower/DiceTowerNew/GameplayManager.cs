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

        [SerializeField] private EquipModalUIControl _equipModalUIControl;

        public override void OnInit()
        {
            _roomsContainer = new RoomsControllersContainer(NetSender, _mainCamera);

            _towerMapController.OnLoadRoom = OnLoadRoom;

            NetSender.ReqTower(0, S2C_ReqTower);

            _topUIManager?.Configure(NetSender);
        }

        private void OnLoadRoom(int floorIndex, int roomIndex)
        {
            NetSender.ReqGeneratedRoom(floorIndex, roomIndex, S2C_ReqGeneratedRoom);
        }

        private void S2C_ReqTower(S2C_ReqTower msg)
        {
            _towerMapController.BuildTower(msg);
        }

        private void S2C_ReqGeneratedRoom(S2C_ReqGeneratedRoom response)
        {
            _currentRoom = _roomsContainer.GetRoom(response.Room.GetType());

            if (_currentRoom != null)
            {
                NetSender.ReqPlayerRunData(msg =>
                {
                    _towerMapController.HideMap();
                    _currentRoom.OnInitialized(msg.RunData, response.Room, PoolManager, _canvasRoom, OnRoomActivityFinished);
                });
            }
            else
            {
                Debug.Log("The room for this game doesn't exist");
            }
        }

        private void OnRoomActivityFinished(ActivityResult result)
        {
            _currentRoom.UI.ResultControl.ShowResult(result, () => CheckRewards(result));

            //if (result.IsPlayerWin)
            //{
            //    _currentRoom.UI.ResultControl.ShowResult(result, () => CheckRewards(result));
            //}
            //else
            //{
            //    NetSender.ReqEndRun((msg) =>
            //    {
            //        ShowRunSummaryUI(msg.Result);
            //    });
            //}
        }

        // Test method, remove
        private void CheckRewards(ActivityResult result)
        {
            if (result.IsPlayerWin)
            {
                if (result.Rewards != null)
                {
                    if (result.Rewards[0] is EquipmentReward)
                    {
                        var reward = (EquipmentReward)result.Rewards[0];

                        NetSender.ReqReplaceEquipment(reward.Type, reward.Value, (msg) =>
                        {
                            Debug.Log("replace equipment: " + reward.Value.Name);
                            OnWinResult(result);
                        });

                        return;
                    }
                    else if (result.Rewards[0] is CurrencyReward)
                    {
                        var reward = (CurrencyReward)result.Rewards[0];

                        // TODO: Remove. This operation has to be done in the server.
                        // Here due the treasure room data is calculated in client side.
                        NetSender.ReqAddCurrency(reward.Type, reward.Amount, (msg) =>
                        {
                            Debug.Log($"Adds currency: {reward.Type}, " + reward.Amount);
                            OnWinResult(result);
                        });
                        //---------------
                        return;
                    }

                    Debug.Log("Reward of type: " + result.Rewards[0].GetType().Name);
                }


                OnWinResult(result);
            }
            else
            {
                NetSender.ReqEndRun((msg) =>
                {
                    ShowRunSummaryUI(msg.Result);
                });
            }
        }

        // After the result is shown and the user clicks continue.
        private void OnWinResult(ActivityResult result)
        {
            //if (result.IsPlayerWin)
            {
                Debug.Log("Player wins");
                NetSender.ReqTowerNextFloor((msg) =>
                {
                    if (msg.Success == ErrorCode.Success)
                    {
                        if (!msg.IsTowerComplete)
                        {
                            _towerMapController.UpdateRoomTowerNodes(msg.FloorIndex);

                            _currentRoom?.OnClosed();
                            _towerMapController.ShowMap();
                        }
                        else
                        {
                            Debug.Log("Tower completed");

                            NetSender.ReqEndRun((msg) =>
                            {
                                ShowRunSummaryUI(msg.Result);
                            });
                        }
                    }
                    else
                    {
                        Debug.LogError("Cannot have next floor, terminal error");
                    }

                });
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

        private void ShowRunSummaryUI(RunResult result)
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
            _currentRoom?.Update();
        }
    }
}