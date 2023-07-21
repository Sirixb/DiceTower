using DiceTower;
using DiceTowerNew.Analytics;
using Newtonsoft.Json;
using PixelCrushers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Analytics;

namespace DiceTowerNew
{
    public class GameplayManager : GameSystemBase
    {
        private IRoomBase _currentRoom;

        // [SerializeField] private TopUIManager _topUIManager;
        [SerializeField] private PersistentTopUIManager _topUIManager;
        [SerializeField] private TowerMapController _towerMapController;
        [SerializeField] private RunActivityResultUIControl _runUIControl;
        [SerializeField] private TowerSelectionUIControl _towerSelectionUIControl;
        [SerializeField] private GameObject backButton;

        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Canvas _canvasRoom;

        private RoomsControllersContainer _roomsContainer;

        public override void OnInit()
        {
            _roomsContainer = new RoomsControllersContainer(NetSender, _mainCamera, AssetManager, DialogueSystemController, EventsNotifier);

            EventsNotifier.CreateEvent(this, GameEvent.OnLevelSelectionScreenEnter);
            EventsNotifier.CreateEvent(this, GameEvent.OnTowerEnd);

            _towerMapController.OnInit(NetSender, PoolManager, EventsNotifier);
            _towerMapController.OnLoadRoom = OnLoadRoom;

            NetSender.ReqTower(TowerType.Classic, S2C_ReqTower);

            // _topUIManager?.Configure(NetSender);
        }

        private void OnLoadRoom(int floorIndex, int roomIndex, int towerindex)
        {
            NetSender.ReqGeneratedRoom(floorIndex, roomIndex, towerindex, S2C_ReqGeneratedRoom);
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
                    if (_currentRoom is CombatRoomController or PVPRoomController or BossRoomController)
                    {
                        _topUIManager.Hide();
                    }

                    _currentRoom.OnInitialized(msg.RunData, response.Room, PoolManager, _canvasRoom, OnRoomActivityFinished);
                });
            }
            else
            {
                Debug.Log("The room for this game doesn't exist");
            }
        }

        [SerializeField] GameObject fieldDataPrefab;
        [SerializeField] Transform parent;
        [SerializeField] List<RunEquipmentUI> RunEquipments = new List<RunEquipmentUI>();
        [SerializeField] GameObject runEquipmentPanel;

        public void ShowEquipment()
        {
            NetSender.ReqCurrentEquipmentRunData((msg) =>
            {
                if (RunEquipments.Count <= 0)
                {
                    for (int i = 0; i < msg.equipment.Count; i++)
                    {
                        GameObject panelObject = Instantiate(fieldDataPrefab, parent);
                        RunEquipmentUI _runEquipmentUI = panelObject.GetComponent<RunEquipmentUI>();
                        RunEquipments.Add(_runEquipmentUI);
                    }
                }
                for (int i = 0; i < RunEquipments.Count; i++)
                {
                    RunEquipments[i].ShowCurrentEquipment(msg.equipment[i], AssetManager);
                }
                runEquipmentPanel.gameObject.SetActive(true);
            });
        }

        private void OnRoomActivityFinished(ActivityResult result)
        {
            _currentRoom.UI.ResultControl.ShowResult(AssetManager, result, () => CheckRewards(result));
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
            SendResultPlayfab(result);

            if (result.ActivityResultType is ActivityResultType.PlayerVictory)
            {
                if (result.Rewards is not null and { Length: > 0 })
                {
                    if (result.Rewards[0] is EquipmentReward)
                    {
                        var reward = (EquipmentReward)result.Rewards[0];

                        if (reward.IsEquip)
                        {
                            OnWinResult(result);
                            NetSender.ReqReplaceEquipment(reward.Type, reward.Value, (msg) =>
                            {
                                Debug.Log("replace equipment: " + reward.Value.Name);
                            });
                            return;
                        }
                    }
                    //	else if (result.Rewards[0] is CurrencyReward)
                    //	{
                    //		var reward = (CurrencyReward)result.Rewards[0];

                    //		// TODO: Remove. This operation has to be done in the server.
                    //		// Here due the treasure room data is calculated in client side.
                    //		NetSender.ReqAddCurrency(reward.Type, reward.Amount, (msg) =>
                    //		{
                    //			Debug.Log($"Adds currency: {reward.Type}, " + reward.Amount);
                    //			OnWinResult(result);
                    //		});
                    //		//---------------
                    //		return;
                    //	}

                    //	Debug.Log("Reward of type: " + result.Rewards[0].GetType().Name);
                    //}
                }

                OnWinResult(result);
            }
            else if (result.ActivityResultType is ActivityResultType.PlayerLose)
            {
                ShowRunSummaryUI();
            }
        }


        private void SendResultPlayfab(ActivityResult result)
        {
            if (result.ActivityResultType == ActivityResultType.PlayerVictory ||
                result.ActivityResultType == ActivityResultType.PlayerLose)
            {
                var roomType = string.Empty;
                var coinsSpent = 0;
                var coinsEarnt = 0;
                var obstacles = default(string[]);

                switch (result)
                {
                    case TreasureRoomActivityResult treasure:
                        roomType = "treasure";

                        if (treasure.Rewards != null)
                        {
                            for (int i = 0; i < treasure.Rewards.Length; i++)
                            {
                                var reward = treasure.Rewards[i];

                                if (reward is CurrencyReward)
                                {
                                    var currency = (reward as CurrencyReward);
                                    coinsEarnt += currency.Amount;
                                }
                            }
                        }
                        break;
                    case PVPRoomResult pvp:
                        roomType = "pvp";

                        coinsEarnt = pvp.CoinsObtained;
                        coinsSpent = pvp.LostCoins;
                        obstacles = pvp.Enemies.Select(x => (x as HumanEnemyData).EnemyType.ToString()).ToArray();

                        break;
                    case BossRoomResult boss:
                        roomType = "boss";

                        coinsEarnt = boss.CoinsObtained;
                        coinsSpent = boss.LostCoins;
                        if(boss.Enemies != null)
                        {
                            obstacles = boss.Enemies.Select(x => (x as NonHumanEnemyData)?.Race.ToString() ?? default)?.ToArray() ?? null;
                        }

                        break;
                    case CombatRoomResult combat: // combat should always came last.
                        roomType = "combat";

                        coinsEarnt = combat.CoinsObtained;
                        coinsSpent = combat.LostCoins;
                        obstacles = combat.Enemies.Select(x => (x as NonHumanEnemyData).Race.ToString()).ToArray(); ;

                        break;
                    case NPCRoomResult npc:
                        roomType = "npc";

                        if (npc.Rewards != null)
                        {
                            for (int i = 0; i < npc.Rewards.Length; i++)
                            {
                                var reward = npc.Rewards[i];

                                if (reward is CurrencyReward)
                                {
                                    var currency = (reward as CurrencyReward);
                                    coinsEarnt += currency.Amount;
                                }
                            }
                        }

                        break;
                }

                PlayfabAnalytics._instance.UpdateRoomEnded(result.ActivityResultType, roomType, obstacles,
                                                           coinsSpent, coinsEarnt);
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
                            _topUIManager.Show();
                            _currentRoom?.OnClosed();
                            _towerMapController.ShowMap();

                            switch (PlayerPrefs.GetInt("Dungeon", 0))
                            {
                                case 0:
                                    AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat);
                                    break;
                                case 1:
                                    AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat_Tower2);
                                    break;
                                case 2:
                                    AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat_Tower3);
                                    break;
                                default:
                                    AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat);
                                    break;
                            }
                        }
                        else
                        {
                            Debug.Log("Tower completed");
                            ShowRunSummaryUI();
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

        private void ShowRunSummaryUI()
        {
            NetSender.ReqPlayerRunData(msg =>
            {
                NetSender.ReqEndRun((endRunResult) =>
                {
                    _runUIControl.ShowResult(AssetManager, endRunResult.Result, () =>
                    {
                        var auxRunID = msg.RunData.RunID;
                        var auxEndedLife = msg.RunData.Life;
                        var auxCurrentCoins = msg.RunData.TotalCoins;

                        var clearedRoomsAmount = msg.RunData.ClearedRooms?.Where(x => x is not RoomType.None)?.Count() ?? 0;
                        var leftRoomsAmount = endRunResult.Result.TowerInfo.Floors.Sum(x => x.RoomTypes.Length) - clearedRoomsAmount;
                        var auxRooms = (Left: leftRoomsAmount, Cleared: clearedRoomsAmount);

                        var auxAccumulatedCurrencyMoves = (Spend: msg.RunData.TotalCoinsSpend, Earned: msg.RunData.TotalCoinsEarned);
                        var auxTowerFloorInfo = endRunResult.Result.TowerInfo.Floors;

                        var auxHeroType = msg.RunData.HeroType;
                        var auxPlayerEquipment = msg.RunData.Equipment;

                        var auxOutcomeType = msg.RunData.OutComeType;
                        var auxOutcome = msg.RunData.OutCome;
                        var auxClearedRooms = msg.RunData.ClearedRooms;

                        PlayfabAnalytics._instance.UpdateRunEnded(
                            auxRunID,
                            auxEndedLife,
                            auxCurrentCoins,
                            auxAccumulatedCurrencyMoves,
                            auxRooms,
                            auxTowerFloorInfo,
                            auxHeroType,
                            auxPlayerEquipment,
                            auxOutcomeType,
                            auxOutcome,
                            auxClearedRooms);

                        _currentRoom?.OnClosed();
                        ScreenManager.GoTo(ScreenCategory.Home);

                        PoolManager.DestroyPools();

                        // TODO: remove this, 
                        _towerSelectionUIControl.gameObject.SetActive(true);

                        EventsNotifier.OnTriggerEvent(this, GameEvent.OnTowerEnd);
                    });
                });
            });

            _topUIManager.Show();
        }

        public override void OnExit()
        {

        }


        public void OnDisable()
        {
            backButton?.SetActive(false);
            _towerSelectionUIControl.gameObject.SetActive(true);
        }

        public void Update()
        {
            _currentRoom?.Update();
        }

    }
}