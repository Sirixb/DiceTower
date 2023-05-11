using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatRoomController : RoomBase<CombatRoomData, CombatRoomUI>
    {
        private readonly List<EnemyBase> _enemiesInRoom;
        private readonly ClientMsgSender _netSender;
        private readonly Camera _camera;

        private PlayerRunData _playerRunData;

        private Stack<PairCompare> _pairing;

        private PairCompare _currentComparison;

        // If another room needs any of these please abstract.
        public CombatRoomController(ClientMsgSender clientSender, Camera camera)
        {
            _netSender = clientSender;
            _camera = camera;

            _enemiesInRoom = new List<EnemyBase>();
        }

        protected override void OnInitialized(PlayerRunData runData, CombatRoomData roomData)
        {
            _playerRunData = runData;

            _pairing = new Stack<PairCompare>();
            _currentComparison = new PairCompare();

            _enemiesInRoom.Clear();



            InstanceEnemies();

            // Dice UI
            RoomUI.DiceUI.Init(roomData.Enemies.Count, PoolManager, OnPlayerDieClick);
            RoomUI.DiceUI.OnRollDice = OnRollDice;
            RoomUI.DiceUI.InteractableRollDiceButton(false);


            RoomUI.BetUIControl.UnBindOnAcceptAction(OnBetAccept);
            RoomUI.BetUIControl.BindOnAcceptAction(OnBetAccept);

            RoomUI.BetUIControl.Show(RoomUI, "Double your bet?", "Enemies will get stronger", false, Consts.WaitToShowBetDoubleScreen);
        }


        private void OnBetAccept(bool accepted)
        {
            Debug.Log("Accept: " + accepted);

            if (accepted)
            {
                for (int i = 0; i < _enemiesInRoom.Count; i++)
                {
                    _enemiesInRoom[i].OnBetIncreased();
                }
            }
            RoomUI.DiceUI.InteractableRollDiceButton(true);

        }

        private void InstanceEnemies()
        {
            // TODO: the positions should be determined by the layout of the level.
            var pos = new Vector3[]
            {
                default,
                new Vector3(-53, 0, 0),
                new Vector3(53, 0, 0),
                new Vector3(0, 100, 0),
            };

            for (int i = 0; i < RoomData.Enemies.Count; i++)
            {
                // At the momment the only enemy being spawn in the goblin.
                var enemy = PoolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, Consts.IDs.GoblinEnemyAssetBundleID, pos[i], null);

                ((IEnemyBase)enemy).Init(new GoblinEnemyData() { Life = 1, EnemyIndex = i }, OnEnemyCliked, _camera);

                // Enemies cannot be clicked before the player rolls the dices
                enemy.InteractionEnabled(false);

                _enemiesInRoom.Add(enemy);
            }

            _playerRunData.TotalCoinsObtained -= _enemiesInRoom.Count;

            UpdateStats();
        }

        private void OnRollDice()
        {
            // :Testing delete-----------------------
            _playerRunData.Equipment.SetEquipment(BodyPart.Head, EquipmentType.PoisonusHelmet, 0);

            // req server to roll the dices
            _netSender.ReqDiceRoll(_enemiesInRoom.Count(x => x.Data.IsAlive), _playerRunData.Equipment, S2C_ReqDiceRollReceive);
        }

        private void OnPlayerDieClick(DiePairInfo dieInfo)
        {
            _currentComparison.PlayerValue = dieInfo.Value;
            _currentComparison.PlayerDieIndex = dieInfo.Index;

            CheckPairsComparison();

            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void OnEnemyCliked(EnemyBase enemy)
        {
            var goblinData = enemy.Data as GoblinEnemyData;

            _currentComparison.EnemyValue = goblinData.CurrentThreshold;
            _currentComparison.EnemyIndex = goblinData.EnemyIndex;
            _currentComparison.CompType = ComparisonType.Threshold;


            CheckPairsComparison();
            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void CheckPairsComparison()
        {
            //if (_currentComparison.IsValid)
            //{
            //    // When a comparison is finished move the stack.
            //    Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
            //   // _pairing.Push(_currentComparison);

            //    // Block Enemy Button
            //    _enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(false);
            //    RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

            //    _netSender.ReqComparePairs(S2C_ReqPairComparisonReceive, _currentComparison);

            //    _currentComparison = new PairCompare();
            //}


            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
                _pairing.Push(_currentComparison);

                // Block Enemy Button
                _enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(false);
                RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == _enemiesInRoom.Count(x => x.isActiveAndEnabled))
            {
                _netSender.ReqComparePairs(S2C_ReqPairsComparisonReceive, _pairing.ToArray());

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        private void S2C_ReqDiceRollReceive(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqDiceRoll;

            if (res.Success == ErrorCode.Success)
            {
                RoomUI.DiceUI.ShowDice(res.Dice);

                // Enable enemies interaction, so the dices can be paired.
                SetEnemiesInteraction(true);
            }
        }

        //private void S2C_ReqPairComparisonReceive(S2C_ResponseBase msg)
        //{
        //    var res = msg as S2C_ReqPairsComparison;

        //    if (res.Success == ErrorCode.Success)
        //    {
        //        for (int i = 0; i < res.Results.Length; i++)
        //        {
        //            var comparisonResult = res.Results[i];

        //            var diff = comparisonResult.Difference;

        //            var enemy = _enemiesInRoom[comparisonResult.EnemyIndex];

        //            if (comparisonResult.IsWin)
        //            {
        //                enemy.gameObject.SetActive(false);
        //                enemy.Data.IsAlive = false;

        //                Debug.Log("Win: " + diff);
        //            }
        //            else
        //            {
        //                //--enemy.InteractionEnabled(true);

        //                _playerRunData.Life = Mathf.Clamp(_playerRunData.Life - diff, 0, Consts.MaxPlayerLife);

        //                UpdateStats();

        //                Debug.Log("Loss: " + diff);
        //            }
        //        }

        //        CheckRoomActivityStatus();
        //    }
        //    else
        //    {
        //        Debug.LogError("Pair comparison error");
        //    }
        //}

        private void S2C_ReqPairsComparisonReceive(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqPairsComparison;

            if (res.Success == ErrorCode.Success)
            {
                for (int i = 0; i < res.Results.Length; i++)
                {
                    var comparisonResult = res.Results[i];

                    var diff = comparisonResult.Difference;

                    var enemy = _enemiesInRoom[comparisonResult.EnemyIndex];

                    if (comparisonResult.IsWin)
                    {
                        enemy.gameObject.SetActive(false);
                        enemy.Data.IsAlive = false;

                        _playerRunData.TotalEnemiesBeaten += 1;

                        Debug.Log("Win: " + diff);
                    }
                    else
                    {
                        enemy.InteractionEnabled(true);

                        _playerRunData.Life = Mathf.Clamp(_playerRunData.Life - diff, 0, Consts.MaxPlayerLife);

                        UpdateStats();

                        Debug.Log("Loss: " + diff);
                    }
                }

                CheckRoomActivityStatus();
            }
            else
            {
                Debug.LogError("Pair comparison error");
            }
        }

        private void CheckRoomActivityStatus()
        {
            if (_playerRunData.Life > 0)
            {
                // RPH: This checks if the room is clear (no enemies left)
                if (_enemiesInRoom.All(x => !x.Data.IsAlive))
                {
                    RoomUI.DiceUI.Restart(false);

                    _playerRunData.TotalCoinsObtained += _enemiesInRoom.Count * 2;

                    OnRoomActivityFinished.Invoke(new CombatRoomResultInfo()
                    {
                        IsPlayerWin = true,
                        TotalCoins = _playerRunData.TotalCoinsObtained,
                        TotalLife = _playerRunData.Life,
                        LostCoins = 0,
                        EnemiesBeaten = _enemiesInRoom.Count

                    });

                    Debug.Log("Room is clear, player wins!");
                }
                else
                {
                    SetEnemiesInteraction(false);

                    RoomUI.DiceUI.Restart();
                }
            }
            else
            {
                Debug.Log("Player died, run lost");

                SetEnemiesInteraction(false);
                RoomUI.DiceUI.Restart(false);

                OnRoomActivityFinished.Invoke(new CombatRoomResultInfo()
                {
                    IsPlayerWin = false,
                    TotalCoins = _playerRunData.TotalCoinsObtained,
                    TotalLife = _playerRunData.Life,
                    LostCoins = _enemiesInRoom.Count, // change this to accomodate to the bet system.
                    EnemiesBeaten = _enemiesInRoom.Count(x => !x.Data.IsAlive)
                });
            }
        }

        private void UpdateStats()
        {
            RoomUI.StatsUI.SetCoinsValue(_playerRunData.TotalCoinsObtained);
            RoomUI.StatsUI.SetLifeValue(_playerRunData.Life);
        }

        private void SetEnemiesInteraction(bool enabled)
        {
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                _enemiesInRoom[i].InteractionEnabled(enabled);
            }
        }

        protected override void OnClosed()
        {
            // TODO: Don't destroy reuse
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                GameObject.Destroy(_enemiesInRoom[i].gameObject);
            }

            Debug.Log("Closing combat room");
        }
    }
}
